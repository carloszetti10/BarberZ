using BarberERP.Api.Compartilhado.Autenticacao;
using BarberERP.Api.Compartilhado.Autorizacao;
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
using Microsoft.Extensions.Caching.Memory;
using Xunit;

namespace BarberERP.Tests.Modulos.Usuarios;

public class UsuarioEPermissoesTests
{
    [Fact]
    public async Task CriarUsuario_ComPerfilColaborador_DeveVincularComPermissoesPadrao()
    {
        await using var db = CriarDb();
        var (propId, _) = await PrepararEmpresaComProprietarioAsync(db, empresaId: 1);

        var (usuarioService, permissaoService, perfilService) = CriarServicos(
            db, usuarioId: propId, empresaId: 1, papel: ConstantesAutenticacao.Papeis.Proprietario);

        var perfis = await perfilService.ListarPaginadoAsync(new FiltroPerfilDto());
        var perfilColaborador = perfis.Itens.Single(p => p.Codigo == ConstantesAutenticacao.CodigosPerfil.Colaborador);

        var criado = await usuarioService.CriarAsync(new CriarUsuarioBarbeariaDto
        {
            Nome = "João Colaborador",
            Email = "joao@salao.com",
            Telefone = "11999999999",
            SenhaProvisoria = "Senha123",
            PerfilIds = [perfilColaborador.Id]
        });

        Assert.Equal("João Colaborador", criado.Nome);
        Assert.Single(criado.Perfis);
        Assert.Equal("Colaborador", criado.Perfis[0].Nome);
        Assert.True(criado.ExigeTrocaSenha);

        var (_, servPermJoao, _) = CriarServicos(
            db, usuarioId: criado.UsuarioId, empresaId: 1, papel: ConstantesAutenticacao.Papeis.Colaborador);

        Assert.True(await servPermJoao.UsuarioAtualTemPermissaoAsync(CatalogoPermissoes.AgendaAgendamentosCriar));
        Assert.False(await servPermJoao.UsuarioAtualTemPermissaoAsync(CatalogoPermissoes.UsuariosCriar));
    }

    [Fact]
    public async Task CriarUsuario_ComPerfilDeOutroEstabelecimento_DeveFalhar404()
    {
        await using var db = CriarDb();
        var (prop1, _) = await PrepararEmpresaComProprietarioAsync(db, empresaId: 1);
        var (prop2, _) = await PrepararEmpresaComProprietarioAsync(db, empresaId: 2);

        var (_, _, perfilSvc2) = CriarServicos(db, usuarioId: prop2, empresaId: 2, papel: ConstantesAutenticacao.Papeis.Proprietario);
        var perfisEmpresa2 = await perfilSvc2.ListarPaginadoAsync(new FiltroPerfilDto());

        var (usuarioSvc1, _, _) = CriarServicos(db, usuarioId: prop1, empresaId: 1, papel: ConstantesAutenticacao.Papeis.Proprietario);

        var ex = await Assert.ThrowsAsync<AplicacaoExcecao>(() => usuarioSvc1.CriarAsync(new CriarUsuarioBarbeariaDto
        {
            Nome = "Invasor",
            Email = "inv@salao.com",
            SenhaProvisoria = "Senha123",
            PerfilIds = [perfisEmpresa2.Itens[0].Id]
        }));

        Assert.Equal(StatusCodes.Status404NotFound, ex.CodigoStatusHttp);
    }

    [Fact]
    public async Task ExcecaoNegada_DevePrevalecerMesmoQuandoMultiplosPerfisConcedem()
    {
        await using var db = CriarDb();
        var (propId, _) = await PrepararEmpresaComProprietarioAsync(db, empresaId: 1);

        var (usuarioSvc, permSvc, perfilSvc) = CriarServicos(
            db, usuarioId: propId, empresaId: 1, papel: ConstantesAutenticacao.Papeis.Proprietario);

        var perfis = await perfilSvc.ListarPaginadoAsync(new FiltroPerfilDto());
        var perfilColaborador = perfis.Itens.Single(p => p.Codigo == ConstantesAutenticacao.CodigosPerfil.Colaborador);

        // Cria um segundo perfil ("Recepcionista") que concede clientes.excluir e agenda.agendamentos.criar
        var perfilRecep = await perfilSvc.CriarAsync(new CriarPerfilDto { Nome = "Recepcionista" });
        await perfilSvc.DefinirPermissoesAsync(perfilRecep.Id, new DefinirPermissoesPerfilDto
        {
            CodigosPermissoes = [CatalogoPermissoes.ClientesExcluir, CatalogoPermissoes.AgendaAgendamentosCriar]
        });

        var criado = await usuarioSvc.CriarAsync(new CriarUsuarioBarbeariaDto
        {
            Nome = "Maria",
            Email = "maria@salao.com",
            SenhaProvisoria = "Senha123",
            PerfilIds = [perfilColaborador.Id, perfilRecep.Id]
        });

        // Nega agenda.agendamentos.criar (que ambos os perfis concedem) e libera financeiro.visualizar (que nenhum concede)
        await permSvc.SalvarExcecoesDoUsuarioAsync(criado.UsuarioEmpresaId, new SalvarExcecoesUsuarioDto
        {
            Excecoes =
            [
                new ItemExcecaoPermissaoDto { CodigoPermissao = CatalogoPermissoes.AgendaAgendamentosCriar, Concedida = false, Motivo = "Bloqueio temporário" },
                new ItemExcecaoPermissaoDto { CodigoPermissao = CatalogoPermissoes.FinanceiroVisualizar, Concedida = true, Motivo = "Fechamento" }
            ]
        });

        var (_, permMaria, _) = CriarServicos(
            db, usuarioId: criado.UsuarioId, empresaId: 1, papel: ConstantesAutenticacao.Papeis.Colaborador);

        // Negação vence todos os perfis
        Assert.False(await permMaria.UsuarioAtualTemPermissaoAsync(CatalogoPermissoes.AgendaAgendamentosCriar));
        // União dos perfis (vem do perfil Recepcionista)
        Assert.True(await permMaria.UsuarioAtualTemPermissaoAsync(CatalogoPermissoes.ClientesExcluir));
        // Exceção concedida libera além dos perfis
        Assert.True(await permMaria.UsuarioAtualTemPermissaoAsync(CatalogoPermissoes.FinanceiroVisualizar));

        var efetivas = await permSvc.ListarPermissoesDoUsuarioAsync(criado.UsuarioEmpresaId);
        Assert.Equal("ExcecaoNegada", efetivas.Single(e => e.Codigo == CatalogoPermissoes.AgendaAgendamentosCriar).Origem);
        Assert.Equal("ExcecaoConcedida", efetivas.Single(e => e.Codigo == CatalogoPermissoes.FinanceiroVisualizar).Origem);
        Assert.Equal("Perfil", efetivas.Single(e => e.Codigo == CatalogoPermissoes.ClientesExcluir).Origem);
    }

    [Fact]
    public async Task Proprietario_NaoPodeAcumularOutroPerfil_ENaoPodeInativarUltimo()
    {
        await using var db = CriarDb();
        var (propId, propVinculoId) = await PrepararEmpresaComProprietarioAsync(db, empresaId: 1);

        var (usuarioSvc, _, perfilSvc) = CriarServicos(
            db, usuarioId: propId, empresaId: 1, papel: ConstantesAutenticacao.Papeis.Proprietario);

        var perfis = await perfilSvc.ListarPaginadoAsync(new FiltroPerfilDto());
        var perfilProp = perfis.Itens.Single(p => p.Codigo == ConstantesAutenticacao.CodigosPerfil.Proprietario);
        var perfilColab = perfis.Itens.Single(p => p.Codigo == ConstantesAutenticacao.CodigosPerfil.Colaborador);

        var exAcumular = await Assert.ThrowsAsync<AplicacaoExcecao>(() => usuarioSvc.CriarAsync(new CriarUsuarioBarbeariaDto
        {
            Nome = "Outro",
            Email = "outro@salao.com",
            SenhaProvisoria = "Senha123",
            PerfilIds = [perfilProp.Id, perfilColab.Id]
        }));
        Assert.Equal(StatusCodes.Status400BadRequest, exAcumular.CodigoStatusHttp);

        var exUltimo = await Assert.ThrowsAsync<AplicacaoExcecao>(() => usuarioSvc.AtualizarAsync(propVinculoId, new AtualizarUsuarioBarbeariaDto
        {
            Nome = "Dono",
            Ativo = false
        }));
        Assert.Equal(StatusCodes.Status400BadRequest, exUltimo.CodigoStatusHttp);
    }

    [Fact]
    public async Task ExcluirPerfilEmUso_DeveFalhar409()
    {
        await using var db = CriarDb();
        var (propId, _) = await PrepararEmpresaComProprietarioAsync(db, empresaId: 1);

        var (usuarioSvc, _, perfilSvc) = CriarServicos(
            db, usuarioId: propId, empresaId: 1, papel: ConstantesAutenticacao.Papeis.Proprietario);

        var custom = await perfilSvc.CriarAsync(new CriarPerfilDto { Nome = "Gerente" });

        await usuarioSvc.CriarAsync(new CriarUsuarioBarbeariaDto
        {
            Nome = "Carlos",
            Email = "carlos@salao.com",
            SenhaProvisoria = "Senha123",
            PerfilIds = [custom.Id]
        });

        var ex = await Assert.ThrowsAsync<AplicacaoExcecao>(() => perfilSvc.ExcluirAsync(custom.Id));
        Assert.Equal(StatusCodes.Status409Conflict, ex.CodigoStatusHttp);
    }

    private static AppDbContext CriarDb()
    {
        var opcoes = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(opcoes);
    }

    private static async Task<(long UsuarioId, long UsuarioEmpresaId)> PrepararEmpresaComProprietarioAsync(AppDbContext db, long empresaId)
    {
        db.Empresas.Add(new Empresa { Id = empresaId, Nome = $"Estabelecimento {empresaId}", Slug = $"est-{empresaId}", Ativa = true });
        var usuario = new Usuario
        {
            Nome = $"Proprietario {empresaId}",
            Email = $"prop{empresaId}@salao.com",
            HashSenha = "hash",
            Ativo = true
        };
        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync();

        var vinculo = new UsuarioEmpresa
        {
            UsuarioId = usuario.Id,
            EmpresaId = empresaId,
            Ativo = true
        };
        db.UsuarioEmpresas.Add(vinculo);
        await db.SaveChangesAsync();

        var (_, permSvc, perfilSvc) = CriarServicos(db, usuario.Id, empresaId, ConstantesAutenticacao.Papeis.Proprietario);
        await permSvc.GarantirCatalogoEPerfisPadraoAsync(empresaId);
        var perfis = await perfilSvc.ListarPaginadoAsync(new FiltroPerfilDto());
        var perfilProp = perfis.Itens.Single(p => p.Codigo == ConstantesAutenticacao.CodigosPerfil.Proprietario);

        db.UsuarioPerfis.Add(new UsuarioPerfil
        {
            EmpresaId = empresaId,
            UsuarioEmpresaId = vinculo.Id,
            PerfilId = perfilProp.Id
        });
        await db.SaveChangesAsync();

        return (usuario.Id, vinculo.Id);
    }

    private static (UsuarioService UsuarioSvc, PermissaoService PermissaoSvc, PerfilService PerfilSvc) CriarServicos(
        AppDbContext db,
        long usuarioId,
        long empresaId,
        string papel)
    {
        var usuarioLogado = new UsuarioLogadoFalso(usuarioId, empresaId, papel);
        var usuarioRepo = new UsuarioRepository(db);
        var permRepo = new PermissaoRepository(db);
        var perfilRepo = new PerfilRepository(db);
        var cache = new MemoryCache(new MemoryCacheOptions());
        var permSvc = new PermissaoService(permRepo, perfilRepo, usuarioRepo, usuarioLogado, cache);
        var perfilSvc = new PerfilService(perfilRepo, permRepo, permSvc, usuarioLogado);
        var usuarioSvc = new UsuarioService(usuarioRepo, perfilRepo, permSvc, usuarioLogado);

        return (usuarioSvc, permSvc, perfilSvc);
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
