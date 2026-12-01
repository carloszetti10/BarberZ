using BarberERP.Api.Compartilhado.Auditoria;
using BarberERP.Api.Compartilhado.Contexto;
using BarberERP.Api.Compartilhado.Excecoes;
using BarberERP.Api.Compartilhado.Persistencia;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;
using Xunit;

namespace BarberERP.Tests.Compartilhado;

public class IsolamentoMultiempresaTests
{
    [Fact]
    public async Task FiltroGlobal_QuandoAutenticado_DeveRetornarApenasRegistrosDaEmpresaAtiva()
    {
        var nomeBanco = Guid.NewGuid().ToString();

        // Grava registros como empresa 1 e como empresa 2
        await using (var dbEmpresa1 = CriarDbInMemory(nomeBanco, new UsuarioLogadoFalso(estaAutenticado: true, empresaId: 1)))
        {
            dbEmpresa1.Auditorias.Add(CriarAuditoria(empresaId: 1, entidadeId: "10"));
            await dbEmpresa1.SaveChangesAsync();
        }

        await using (var dbEmpresa2 = CriarDbInMemory(nomeBanco, new UsuarioLogadoFalso(estaAutenticado: true, empresaId: 2)))
        {
            dbEmpresa2.Auditorias.Add(CriarAuditoria(empresaId: 2, entidadeId: "20"));
            await dbEmpresa2.SaveChangesAsync();
        }

        // Consulta como empresa 1 -> só enxerga registros da empresa 1
        await using var dbLeitura1 = CriarDbInMemory(nomeBanco, new UsuarioLogadoFalso(estaAutenticado: true, empresaId: 1));
        var lista1 = await dbLeitura1.Auditorias.ToListAsync();

        var item1 = Assert.Single(lista1);
        Assert.Equal(1, item1.EmpresaId);
    }

    [Fact]
    public async Task FiltroGlobal_QuandoNaoAutenticado_NaoDeveLancarExcecao()
    {
        var nomeBanco = Guid.NewGuid().ToString();
        await using var db = CriarDbInMemory(nomeBanco, new UsuarioLogadoFalso(estaAutenticado: false, empresaId: 0));

        var lista = await db.Auditorias.ToListAsync();

        Assert.Empty(lista);
    }

    [Fact]
    public async Task IsolamentoEmpresaInterceptor_DeveBloquearGravacaoDeOutraEmpresa()
    {
        var nomeBanco = Guid.NewGuid().ToString();
        await using var dbEmpresa1 = CriarDbInMemory(nomeBanco, new UsuarioLogadoFalso(estaAutenticado: true, empresaId: 1));

        // Usuário autenticado na empresa 1 tentando gravar registro com EmpresaId = 2
        dbEmpresa1.Auditorias.Add(CriarAuditoria(empresaId: 2, entidadeId: "99"));

        await Assert.ThrowsAsync<InfraestruturaExcecao>(() => dbEmpresa1.SaveChangesAsync());
    }

    [Fact]
    [Trait("Categoria", "Integracao")]
    public async Task PostgreSqlReal_DeveAplicarMigrationEIsolarDadosEntreEmpresas()
    {
        await using var container = new PostgreSqlBuilder()
            .WithImage("postgres:16-alpine")
            .Build();

        await container.StartAsync();

        var stringConexao = container.GetConnectionString();

        // Aplica migrations reais no PostgreSQL
        await using (var dbMigrate = CriarDbPostgres(stringConexao, new UsuarioLogadoFalso(estaAutenticado: false, empresaId: 0)))
        {
            await dbMigrate.Database.MigrateAsync();
        }

        // Grava registro na empresa 1 e tenta gravar na empresa 2 usando sessão da empresa 1
        await using var dbEmpresa1 = CriarDbPostgres(stringConexao, new UsuarioLogadoFalso(estaAutenticado: true, empresaId: 1));
        dbEmpresa1.Auditorias.Add(CriarAuditoria(empresaId: 1, entidadeId: "100"));
        await dbEmpresa1.SaveChangesAsync();

        dbEmpresa1.Auditorias.Add(CriarAuditoria(empresaId: 2, entidadeId: "200"));
        await Assert.ThrowsAsync<InfraestruturaExcecao>(() => dbEmpresa1.SaveChangesAsync());
    }

    private static AppDbContext CriarDbInMemory(string nomeBanco, IUsuarioLogado usuarioLogado)
    {
        var opcoes = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(nomeBanco)
            .AddInterceptors(new IsolamentoEmpresaInterceptor(usuarioLogado))
            .Options;

        return new AppDbContext(opcoes, usuarioLogado);
    }

    private static AppDbContext CriarDbPostgres(string stringConexao, IUsuarioLogado usuarioLogado)
    {
        var opcoes = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(stringConexao)
            .AddInterceptors(new IsolamentoEmpresaInterceptor(usuarioLogado))
            .Options;

        return new AppDbContext(opcoes, usuarioLogado);
    }

    private static RegistroAuditoria CriarAuditoria(long empresaId, string entidadeId) => new()
    {
        EmpresaId = empresaId,
        UsuarioId = 1,
        Entidade = "Servico",
        EntidadeId = entidadeId,
        Acao = "Inclusao",
        ValoresDepois = "{\"Preco\":50.00}",
        CriadoEm = DateTime.UtcNow,
        CorrelationId = "corr-isolamento"
    };

    private sealed class UsuarioLogadoFalso(bool estaAutenticado, long empresaId) : IUsuarioLogado
    {
        public bool EstaAutenticado => estaAutenticado;
        public long? SessaoId => estaAutenticado ? 1 : null;
        public long UsuarioId => estaAutenticado ? 1 : throw new InfraestruturaExcecao("Sem usuário.");
        public long EmpresaId => estaAutenticado ? empresaId : throw new InfraestruturaExcecao("Sem empresa.");
        public string Papel => estaAutenticado ? "Proprietario" : throw new InfraestruturaExcecao("Sem papel.");
        public string CorrelationId => "corr-teste";
    }
}
