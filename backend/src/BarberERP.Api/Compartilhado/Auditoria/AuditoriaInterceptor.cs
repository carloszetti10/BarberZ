using System.Text.Json;
using BarberERP.Api.Compartilhado.Autenticacao;
using BarberERP.Api.Compartilhado.Contexto;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace BarberERP.Api.Compartilhado.Auditoria;

/// <summary>
/// Grava automaticamente na tabela "auditoria" toda inclusão, alteração e exclusão
/// de entidades marcadas com IAuditavel. Campos sensíveis aparecem como "***".
/// </summary>
public class AuditoriaInterceptor : SaveChangesInterceptor
{
    private static readonly string[] PalavrasSensiveis = ["senha", "hash", "token", "segredo", "secret", "password"];

    private readonly IUsuarioLogado _usuarioLogado;
    private readonly List<(EntityEntry Entrada, RegistroAuditoria Registro)> _pendentes = new();
    private bool _gravandoAuditoria;

    public AuditoriaInterceptor(IUsuarioLogado usuarioLogado)
    {
        _usuarioLogado = usuarioLogado;
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        CapturarAlteracoes(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        CapturarAlteracoes(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        if (PrepararGravacao(eventData.Context))
        {
            try
            {
                eventData.Context!.SaveChanges();
            }
            finally
            {
                _pendentes.Clear();
                _gravandoAuditoria = false;
            }
        }

        return base.SavedChanges(eventData, result);
    }

    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData,
        int result,
        CancellationToken cancellationToken = default)
    {
        if (PrepararGravacao(eventData.Context))
        {
            try
            {
                await eventData.Context!.SaveChangesAsync(cancellationToken);
            }
            finally
            {
                _pendentes.Clear();
                _gravandoAuditoria = false;
            }
        }

        return await base.SavedChangesAsync(eventData, result, cancellationToken);
    }

    // Antes de salvar no banco, monta o registro de auditoria para cada entidade IAuditavel alterada.
    private void CapturarAlteracoes(DbContext? contexto)
    {
        if (contexto == null || _gravandoAuditoria)
            return;

        _pendentes.Clear();

        foreach (var entrada in contexto.ChangeTracker.Entries())
        {
            if (entrada.Entity is not IAuditavel)
                continue;

            if (entrada.State != EntityState.Added
                && entrada.State != EntityState.Modified
                && entrada.State != EntityState.Deleted)
                continue;

            var antes = new Dictionary<string, object?>();
            var depois = new Dictionary<string, object?>();

            PreencherValores(entrada, antes, depois);

            // Se foi marcada como Modified mas nada mudou de fato, não grava auditoria vazia.
            if (entrada.State == EntityState.Modified && antes.Count == 0 && depois.Count == 0)
                continue;

            var registro = new RegistroAuditoria
            {
                EmpresaId = ObterEmpresaId(entrada),
                UsuarioId = _usuarioLogado.EstaAutenticado ? _usuarioLogado.UsuarioId : null,
                Entidade = entrada.Metadata.ClrType.Name,
                EntidadeId = ObterChavePrimaria(entrada),
                Acao = ObterNomeAcao(entrada.State),
                ValoresAntes = antes.Count > 0 ? JsonSerializer.Serialize(antes) : null,
                ValoresDepois = depois.Count > 0 ? JsonSerializer.Serialize(depois) : null,
                CriadoEm = DateTime.UtcNow,
                CorrelationId = _usuarioLogado.CorrelationId
            };

            _pendentes.Add((entrada, registro));
        }
    }

    // Depois de salvar, o banco já gerou o ID final dos novos registros; atualiza o EntidadeId e grava a auditoria.
    private bool PrepararGravacao(DbContext? contexto)
    {
        if (contexto == null || _gravandoAuditoria || _pendentes.Count == 0)
            return false;

        _gravandoAuditoria = true;

        foreach (var item in _pendentes)
        {
            item.Registro.EntidadeId = ObterChavePrimaria(item.Entrada);
            contexto.Set<RegistroAuditoria>().Add(item.Registro);
        }

        return true;
    }

    private static void PreencherValores(
        EntityEntry entrada,
        Dictionary<string, object?> antes,
        Dictionary<string, object?> depois)
    {
        foreach (var prop in entrada.Properties)
        {
            if (prop.IsTemporary)
                continue;

            var nome = prop.Metadata.Name;
            var sensivel = EhCampoSensivel(nome);

            if (entrada.State == EntityState.Added)
            {
                depois[nome] = sensivel ? "***" : prop.CurrentValue;
            }
            else if (entrada.State == EntityState.Deleted)
            {
                antes[nome] = sensivel ? "***" : prop.OriginalValue;
            }
            else if (entrada.State == EntityState.Modified && prop.IsModified)
            {
                antes[nome] = sensivel ? "***" : prop.OriginalValue;
                depois[nome] = sensivel ? "***" : prop.CurrentValue;
            }
        }
    }

    private static bool EhCampoSensivel(string nomePropriedade)
    {
        foreach (var palavra in PalavrasSensiveis)
        {
            if (nomePropriedade.Contains(palavra, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    private long ObterEmpresaId(EntityEntry entrada)
    {
        var propEmpresa = entrada.Properties.FirstOrDefault(p => p.Metadata.Name == "EmpresaId");
        if (propEmpresa?.CurrentValue is long empresaId)
            return empresaId;

        return _usuarioLogado.EstaAutenticado && _usuarioLogado.Papel != ConstantesAutenticacao.Papeis.AdmSistema
            ? _usuarioLogado.EmpresaId
            : 0;
    }

    private static string ObterNomeAcao(EntityState estado)
    {
        if (estado == EntityState.Added) return "Inclusao";
        if (estado == EntityState.Modified) return "Alteracao";
        if (estado == EntityState.Deleted) return "Exclusao";
        return string.Empty;
    }

    private static string ObterChavePrimaria(EntityEntry entrada)
    {
        var chaves = new List<string>();

        foreach (var prop in entrada.Properties)
        {
            if (prop.Metadata.IsPrimaryKey())
                chaves.Add(prop.CurrentValue?.ToString() ?? string.Empty);
        }

        return string.Join(",", chaves);
    }
}
