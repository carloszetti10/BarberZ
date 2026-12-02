using BarberERP.Api.Compartilhado.Autenticacao;
using BarberERP.Api.Compartilhado.Comum;
using BarberERP.Api.Compartilhado.Contexto;
using BarberERP.Api.Compartilhado.Excecoes;
using BarberERP.Api.Compartilhado.Persistencia;
using BarberERP.Api.Modulos.Empresas.Models;
using BarberERP.Api.Modulos.Usuarios.Dtos;
using BarberERP.Api.Modulos.Usuarios.Models;
using BarberERP.Api.Modulos.Usuarios.Repositories;
using BarberERP.Api.Modulos.Usuarios.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BarberERP.Tests.Modulos.Usuarios;

public class UsuarioEPermissoesTests
{
    [Fact]
    public async Task CriarUsuario_ComGrupoDaBarbearia_DeveVincularComPermissoesDoGrupo()
    {
        await using var db = CriarDb();
        db.Empresas.Add(new Empresa { Id = 1, Nome = "Barbearia 1", Slug = "b1", Ativa = true });
        await db.SaveChangesAsync();

        var (usuarioService, permissaoService) = CriarServicos(db, usuarioId: 99, empresaId: 1, papel: ConstantesAutenticacao.Papeis.Proprietario);

        var grupos = await permissaoService.ListarGruposDaEmpresaAsync();
        var grupoBarbeiro = grupos.Single(g => g.Nome == ConstantesAutenticacao.Papeis.Barbeiro);

        var criado = await usuarioService.CriarAsync(new CriarUsuarioBarbeariaDto
        {
            Nome = "João Barbeiro",
            Email = "joao@barber.com",
            Telefone = "11999999999",
            SenhaProvisoria = "Senha123",
            GrupoId = grupoBarbeiro.Id
        });

        Assert.Equal("João Barbeiro", criado.Nome);
        Assert.Equal(grupoBarbeiro.Id, criado.GrupoId);
        Assert.Equal("Barbeiro", criado.NomeGrupo);
        Assert.True(criado.ExigeTrocaSenha);

        // Barbeiro recém-criado já herda permissão do grupo ("agenda.lancar") e não tem "usuarios.gerenciar"
        var (_, servPermJoao) = CriarServicos(db, usuarioId: criado.UsuarioId, empresaId: 1, papel: ConstantesAutenticacao.Papeis.Barbeiro);
        Assert.True(await servPermJoao.UsuarioAtualTemPermissaoAsync("agenda.lancar"));
        Assert.False(await servPermJoao.UsuarioAtualTemPermissaoAsync("usuarios.gerenciar"));
    }

    [Fact]
    public async Task CriarUsuario_ComGrupoDeOutraBarbearia_DeveFalhar()
    {
        await using var db = CriarDb();
        db.Empresas.AddRange(
            new Empresa { Id = 1, Nome = "B1", Slug = "b1", Ativa = true },
            new Empresa { Id = 2, Nome = "B2", Slug = "b2", Ativa = true });
        await db.SaveChangesAsync();

        var (_, permEmpresa2) = CriarServicos(db, usuarioId: 1, empresaId: 2, papel: ConstantesAutenticacao.Papeis.Proprietario);
        var gruposEmpresa2 = await permEmpresa2.ListarGruposDaEmpresaAsync();

        var (usuarioEmpresa1, _) = CriarServicos(db, usuarioId: 2, empresaId: 1, papel: ConstantesAutenticacao.Papeis.Proprietario);

        var ex = await Assert.ThrowsAsync<AplicacaoExcecao>(() => usuarioEmpresa1.CriarAsync(new CriarUsuarioBarbeariaDto
        {
            Nome = "Invasor",
            Email = "inv@barber.com",
            SenhaProvisoria = "Senha123",
            GrupoId = gruposEmpresa2[0].Id
        }));

        Assert.Equal(StatusCodes.Status404NotFound, ex.CodigoStatusHttp);
    }

    [Fact]
    public async Task ExcecaoIndividual_DeveSobrescreverPermissaoDoGrupo()
    {
        await using var db = CriarDb();
        db.Empresas.Add(new Empresa { Id = 1, Nome = "B1", Slug = "b1", Ativa = true });
        await db.SaveChangesAsync();

        var (usuarioService, permissaoService) = CriarServicos(db, usuarioId: 99, empresaId: 1, papel: ConstantesAutenticacao.Papeis.Proprietario);
        var grupos = await permissaoService.ListarGruposDaEmpresaAsync();
        var grupoBarbeiro = grupos.Single(g => g.Nome == ConstantesAutenticacao.Papeis.Barbeiro);

        var criado = await usuarioService.CriarAsync(new CriarUsuarioBarbeariaDto
        {
            Nome = "João",
            Email = "joao@barber.com",
            SenhaProvisoria = "Senha123",
            GrupoId = grupoBarbeiro.Id
        });

        var catalogo = await permissaoService.ListarCatalogoAsync();
        var permCadastrarClientes = catalogo.Single(p => p.Codigo == "clientes.cadastrar");
        var permAgendaLancar = catalogo.Single(p => p.Codigo == "agenda.lancar");

        // Libera "clientes.cadastrar" (que o grupo Barbeiro não tem) e bloqueia "agenda.lancar" (que o grupo tem)
        await permissaoService.SalvarExcecoesDoUsuarioAsync(criado.UsuarioEmpresaId, new SalvarExcecoesUsuarioDto
        {
            Excecoes =
            [
                new ItemExcecaoPermissaoDto { PermissaoId = permCadastrarClientes.Id, Permitido = true },
                new ItemExcecaoPermissaoDto { PermissaoId = permAgendaLancar.Id, Permitido = false }
            ]
        });

        var (_, servPermJoao) = CriarServicos(db, usuarioId: criado.UsuarioId, empresaId: 1, papel: ConstantesAutenticacao.Papeis.Barbeiro);

        Assert.True(await servPermJoao.UsuarioAtualTemPermissaoAsync("clientes.cadastrar"));
        Assert.False(await servPermJoao.UsuarioAtualTemPermissaoAsync("agenda.lancar"));
    }

    [Fact]
    public async Task BarbeiroSemPermissao_NaoPodeCadastrarUsuario_MasPodeSeReceberExcecao()
    {
        await using var db = CriarDb();
        db.Empresas.Add(new Empresa { Id = 1, Nome = "B1", Slug = "b1", Ativa = true });
        await db.SaveChangesAsync();

        var (propUsuarioSvc, propPermSvc) = CriarServicos(db, usuarioId: 99, empresaId: 1, papel: ConstantesAutenticacao.Papeis.Proprietario);
        var grupos = await propPermSvc.ListarGruposDaEmpresaAsync();
        var grupoBarbeiro = grupos.Single(g => g.Nome == ConstantesAutenticacao.Papeis.Barbeiro);

        var barbeiro = await propUsuarioSvc.CriarAsync(new CriarUsuarioBarbeariaDto
        {
            Nome = "Barbeiro",
            Email = "barbeiro@barber.com",
            SenhaProvisoria = "Senha123",
            GrupoId = grupoBarbeiro.Id
        });

        var (barbUsuarioSvc, _) = CriarServicos(db, usuarioId: barbeiro.UsuarioId, empresaId: 1, papel: ConstantesAutenticacao.Papeis.Barbeiro);

        var ex = await Assert.ThrowsAsync<AplicacaoExcecao>(() => barbUsuarioSvc.ListarPaginadoAsync(new FiltroPaginadoDto()));
        Assert.Equal(StatusCodes.Status403Forbidden, ex.CodigoStatusHttp);

        // Concede exceção individual para "usuarios.gerenciar"
        var catalogo = await propPermSvc.ListarCatalogoAsync();
        var permUsuarios = catalogo.Single(p => p.Codigo == "usuarios.gerenciar");
        await propPermSvc.SalvarExcecoesDoUsuarioAsync(barbeiro.UsuarioEmpresaId, new SalvarExcecoesUsuarioDto
        {
            Excecoes = [new ItemExcecaoPermissaoDto { PermissaoId = permUsuarios.Id, Permitido = true }]
        });

        var lista = await barbUsuarioSvc.ListarPaginadoAsync(new FiltroPaginadoDto());
        Assert.Single(lista.Itens);
    }

    private static AppDbContext CriarDb()
    {
        var opcoes = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(opcoes);
    }

    private static (UsuarioService UsuarioSvc, PermissaoService PermissaoSvc) CriarServicos(
        AppDbContext db,
        long usuarioId,
        long empresaId,
        string papel)
    {
        var usuarioLogado = new UsuarioLogadoFalso(usuarioId, empresaId, papel);
        var usuarioRepo = new UsuarioRepository(db);
        var permRepo = new PermissaoRepository(db);
        var permSvc = new PermissaoService(permRepo, usuarioRepo, usuarioLogado);
        var usuarioSvc = new UsuarioService(usuarioRepo, permRepo, permSvc, usuarioLogado);

        return (usuarioSvc, permSvc);
    }

    [Fact]
    public async Task ListarGruposDaEmpresaAsync_BarbeiroSemPermissao_DeveLancar403()
    {
        using var db = CriarDb();
        var (_, permSvc) = CriarServicos(db, usuarioId: 99, empresaId: 1, papel: "Barbeiro");

        var ex = await Assert.ThrowsAsync<AplicacaoExcecao>(() => permSvc.ListarGruposDaEmpresaAsync());
        Assert.Equal(403, ex.CodigoStatusHttp);
    }

    [Fact]
    public async Task AtualizarPermissoesDoGrupoAsync_ComPermissaoInexistente_DeveLancar400()
    {
        using var db = CriarDb();
        var (_, permSvc) = CriarServicos(db, usuarioId: 1, empresaId: 1, papel: "Proprietario");
        var grupos = await permSvc.ListarGruposDaEmpresaAsync();
        var grupoBarbeiro = grupos.First(g => g.Nome == "Barbeiro");

        var ex = await Assert.ThrowsAsync<AplicacaoExcecao>(() =>
            permSvc.AtualizarPermissoesDoGrupoAsync(grupoBarbeiro.Id, new AtualizarPermissoesGrupoDto
            {
                PermissaoIds = [999999]
            }));

        Assert.Equal(400, ex.CodigoStatusHttp);
    }

    private sealed class UsuarioLogadoFalso(long usuarioId, long empresaId, string papel) : IUsuarioLogado
    {
        public bool EstaAutenticado => true;
        public long? SessaoId => 1;
        public long UsuarioId => usuarioId;
        public long EmpresaId => empresaId;
        public string Papel => papel;
        public string CorrelationId => "corr-teste";
    }
}
