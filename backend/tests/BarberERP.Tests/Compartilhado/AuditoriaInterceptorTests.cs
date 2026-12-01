using BarberERP.Api.Compartilhado.Auditoria;
using BarberERP.Api.Compartilhado.Contexto;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BarberERP.Tests.Compartilhado;

public class AuditoriaInterceptorTests
{
    [Fact]
    public async Task AuditoriaInterceptor_DeveAuditarInclusaoEMascararCamposSensiveis()
    {
        await using var contexto = CriarDbContextDeTeste();

        var novoServico = new ServicoAuditavelTeste
        {
            EmpresaId = 15,
            Nome = "Corte Degrade",
            Preco = 50.00m,
            SenhaIntegracao = "segredo-super-secreto"
        };

        contexto.Servicos.Add(novoServico);
        await contexto.SaveChangesAsync();

        var registros = await contexto.Auditorias.ToListAsync();

        var auditoria = Assert.Single(registros);
        Assert.Equal(15, auditoria.EmpresaId);
        Assert.Equal(3, auditoria.UsuarioId);
        Assert.Equal(nameof(ServicoAuditavelTeste), auditoria.Entidade);
        Assert.Equal(novoServico.Id.ToString(), auditoria.EntidadeId);
        Assert.Equal("Inclusao", auditoria.Acao);
        Assert.Null(auditoria.ValoresAntes);
        Assert.NotNull(auditoria.ValoresDepois);
        Assert.Contains("Corte Degrade", auditoria.ValoresDepois);
        Assert.Contains("***", auditoria.ValoresDepois);
        Assert.DoesNotContain("segredo-super-secreto", auditoria.ValoresDepois);
        Assert.Equal("corr-auditoria", auditoria.CorrelationId);
    }

    [Fact]
    public async Task AuditoriaInterceptor_DeveAuditarAlteracaoEExclusao()
    {
        await using var contexto = CriarDbContextDeTeste();

        var servico = new ServicoAuditavelTeste
        {
            EmpresaId = 15,
            Nome = "Barba",
            Preco = 30.00m,
            SenhaIntegracao = "abc"
        };

        contexto.Servicos.Add(servico);
        await contexto.SaveChangesAsync();

        servico.Preco = 35.00m;
        await contexto.SaveChangesAsync();

        contexto.Servicos.Remove(servico);
        await contexto.SaveChangesAsync();

        var registros = await contexto.Auditorias.OrderBy(r => r.Id).ToListAsync();

        Assert.Equal(3, registros.Count);
        Assert.Equal("Inclusao", registros[0].Acao);

        Assert.Equal("Alteracao", registros[1].Acao);
        Assert.Contains("30.00", registros[1].ValoresAntes);
        Assert.Contains("35.00", registros[1].ValoresDepois);

        Assert.Equal("Exclusao", registros[2].Acao);
        Assert.NotNull(registros[2].ValoresAntes);
        Assert.Null(registros[2].ValoresDepois);
    }

    [Fact]
    public async Task AuditoriaInterceptor_NaoDeveAuditarEntidadeSemIAuditavel()
    {
        await using var contexto = CriarDbContextDeTeste();

        contexto.NaoAuditaveis.Add(new EntidadeNaoAuditavelTeste { Descricao = "Temporaria" });
        await contexto.SaveChangesAsync();

        Assert.Empty(await contexto.Auditorias.ToListAsync());
    }

    private static DbContextAuditoriaTeste CriarDbContextDeTeste()
    {
        var usuarioLogado = new UsuarioLogadoTeste(empresaId: 15, usuarioId: 3, correlationId: "corr-auditoria");
        var interceptor = new AuditoriaInterceptor(usuarioLogado);

        var opcoes = new DbContextOptionsBuilder<DbContextAuditoriaTeste>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .AddInterceptors(interceptor)
            .Options;

        return new DbContextAuditoriaTeste(opcoes);
    }

    private sealed class DbContextAuditoriaTeste(DbContextOptions<DbContextAuditoriaTeste> opcoes) : DbContext(opcoes)
    {
        public DbSet<RegistroAuditoria> Auditorias => Set<RegistroAuditoria>();
        public DbSet<ServicoAuditavelTeste> Servicos => Set<ServicoAuditavelTeste>();
        public DbSet<EntidadeNaoAuditavelTeste> NaoAuditaveis => Set<EntidadeNaoAuditavelTeste>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new AuditoriaConfiguration());
        }
    }

    private sealed class ServicoAuditavelTeste : IAuditavel
    {
        public long Id { get; set; }
        public long EmpresaId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public string SenhaIntegracao { get; set; } = string.Empty;
    }

    private sealed class EntidadeNaoAuditavelTeste
    {
        public long Id { get; set; }
        public string Descricao { get; set; } = string.Empty;
    }

    private sealed class UsuarioLogadoTeste(long empresaId, long usuarioId, string correlationId) : IUsuarioLogado
    {
        public bool EstaAutenticado => true;
        public long? SessaoId => 1;
        public long UsuarioId => usuarioId;
        public long EmpresaId => empresaId;
        public string Papel => "Proprietario";
        public string CorrelationId => correlationId;
    }
}
