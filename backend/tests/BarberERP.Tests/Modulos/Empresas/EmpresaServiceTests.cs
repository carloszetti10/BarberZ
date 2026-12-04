using BarberERP.Api.Compartilhado.Autenticacao;
using BarberERP.Api.Compartilhado.Contexto;
using BarberERP.Api.Compartilhado.Excecoes;
using BarberERP.Api.Compartilhado.Persistencia;
using BarberERP.Api.Modulos.Empresas.Dtos;
using BarberERP.Api.Modulos.Empresas.Repositories;
using BarberERP.Api.Modulos.Empresas.Services;
using BarberERP.Api.Modulos.Usuarios.Repositories;
using BarberERP.Api.Modulos.Usuarios.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Xunit;

namespace BarberERP.Tests.Modulos.Empresas;

public class EmpresaServiceTests
{
    [Fact]
    public async Task CriarEmpresa_ComResponsavel_DeveCriarEmpresaPerfisEProprietario()
    {
        await using var db = CriarDb();
        var service = CriarService(db);

        var criada = await service.CriarEmpresaAsync(new SalvarEmpresaMasterDto
        {
            Nome = "Barbearia Modelo",
            Ativa = true,
            ResponsavelNome = "Carlos Silva",
            ResponsavelEmail = "carlos@modelo.com",
            SenhaProvisoria = "Senha1234"
        });

        Assert.Equal("Barbearia Modelo", criada.Nome);
        Assert.Equal("barbearia-modelo", criada.Slug);
        Assert.Equal("Carlos Silva", criada.ResponsavelNome);
        Assert.Equal("carlos@modelo.com", criada.ResponsavelEmail);
        Assert.Equal(1, criada.TotalUsuarios);

        var painel = await service.ObterPainelAsync();
        Assert.Equal(1, painel.TotalEmpresas);
        Assert.Equal(1, painel.EmpresasAtivas);
        Assert.Equal(1, painel.TotalUsuarios);
        Assert.Single(painel.Usuarios);
        Assert.Equal("Proprietário", painel.Usuarios[0].Perfil);
    }

    [Fact]
    public async Task CriarEmpresa_ComSlugExplicitoDuplicado_DeveLancarConflito()
    {
        await using var db = CriarDb();
        var service = CriarService(db);

        await service.CriarEmpresaAsync(new SalvarEmpresaMasterDto
        {
            Nome = "Barbearia Um",
            Slug = "barbearia-um"
        });

        var ex = await Assert.ThrowsAsync<AplicacaoExcecao>(() =>
            service.CriarEmpresaAsync(new SalvarEmpresaMasterDto
            {
                Nome = "Barbearia Dois",
                Slug = "barbearia-um"
            }));

        Assert.Equal(409, ex.CodigoStatusHttp);
    }

    [Fact]
    public async Task CriarUsuarioMaster_DeveVincularUsuarioAEmpresaExistente()
    {
        await using var db = CriarDb();
        var service = CriarService(db);

        var empresa = await service.CriarEmpresaAsync(new SalvarEmpresaMasterDto
        {
            Nome = "Studio Corte"
        });

        var usuario = await service.CriarUsuarioMasterAsync(new CriarUsuarioMasterDto
        {
            EmpresaId = empresa.Id,
            Nome = "Lucas Barbeiro",
            Email = "lucas@studiocorte.com",
            SenhaProvisoria = "Senha1234",
            CodigoPerfil = ConstantesAutenticacao.CodigosPerfil.Colaborador,
            Ativo = true
        });

        Assert.Equal("Studio Corte", usuario.Empresa);
        Assert.Equal("Colaborador", usuario.Perfil);
        Assert.True(usuario.Ativo);
    }

    [Fact]
    public async Task ExcluirEmpresa_ComUsuarioVinculado_DeveLancarConflito_ESemUsuarioDeveExcluir()
    {
        await using var db = CriarDb();
        var service = CriarService(db);

        var comUsuario = await service.CriarEmpresaAsync(new SalvarEmpresaMasterDto
        {
            Nome = "Com Usuario",
            ResponsavelNome = "Ana",
            ResponsavelEmail = "ana@comusuario.com",
            SenhaProvisoria = "Senha1234"
        });

        var ex = await Assert.ThrowsAsync<AplicacaoExcecao>(() =>
            service.ExcluirEmpresaAsync(comUsuario.Id));
        Assert.Equal(409, ex.CodigoStatusHttp);

        var semUsuario = await service.CriarEmpresaAsync(new SalvarEmpresaMasterDto
        {
            Nome = "Sem Usuario"
        });

        await service.ExcluirEmpresaAsync(semUsuario.Id);

        var painel = await service.ObterPainelAsync();
        Assert.Single(painel.Empresas);
        Assert.Equal(comUsuario.Id, painel.Empresas[0].Id);
    }

    private static AppDbContext CriarDb()
    {
        var opcoes = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(opcoes, new UsuarioMasterFalso());
    }

    private static EmpresaService CriarService(AppDbContext db)
    {
        var usuarioLogado = new UsuarioMasterFalso();
        var empresaRepo = new EmpresaRepository(db);
        var usuarioRepo = new UsuarioRepository(db);
        var perfilRepo = new PerfilRepository(db);
        var permRepo = new PermissaoRepository(db);
        var cache = new MemoryCache(new MemoryCacheOptions());
        var permSvc = new PermissaoService(permRepo, perfilRepo, usuarioRepo, usuarioLogado, cache);

        return new EmpresaService(empresaRepo, usuarioRepo, perfilRepo, permSvc);
    }

    private sealed class UsuarioMasterFalso : IUsuarioLogado
    {
        public bool EstaAutenticado => true;
        public long? SessaoId => 1;
        public long UsuarioId => 1;
        public long EmpresaId => 0;
        public string Papel => ConstantesAutenticacao.Papeis.AdmSistema;
        public string CorrelationId => "corr-master";
    }
}
