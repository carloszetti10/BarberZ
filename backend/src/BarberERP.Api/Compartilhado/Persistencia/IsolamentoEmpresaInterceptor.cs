using BarberERP.Api.Compartilhado.Autenticacao;
using BarberERP.Api.Compartilhado.Contexto;
using BarberERP.Api.Compartilhado.Excecoes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace BarberERP.Api.Compartilhado.Persistencia;

/// <summary>
/// Impede que uma requisição autenticada grave, altere ou exclua dados pertencentes a outra barbearia.
/// </summary>
public class IsolamentoEmpresaInterceptor : SaveChangesInterceptor
{
    private readonly IUsuarioLogado _usuarioLogado;

    public IsolamentoEmpresaInterceptor(IUsuarioLogado usuarioLogado)
    {
        _usuarioLogado = usuarioLogado;
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        ValidarIsolamento(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ValidarIsolamento(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void ValidarIsolamento(DbContext? contexto)
    {
        if (contexto == null
            || !_usuarioLogado.EstaAutenticado
            || _usuarioLogado.Papel == ConstantesAutenticacao.Papeis.AdmSistema)
            return;

        var empresaAtiva = _usuarioLogado.EmpresaId;

        foreach (var entrada in contexto.ChangeTracker.Entries<IEntidadeDaEmpresa>())
        {
            if (entrada.State != EntityState.Added
                && entrada.State != EntityState.Modified
                && entrada.State != EntityState.Deleted)
                continue;

            // Se for inclusão e EmpresaId não foi preenchido, assume a barbearia da sessão atual.
            if (entrada.State == EntityState.Added && entrada.Entity.EmpresaId == 0)
            {
                entrada.Entity.EmpresaId = empresaAtiva;
                continue;
            }

            if (entrada.Entity.EmpresaId != empresaAtiva)
            {
                throw new InfraestruturaExcecao(
                    $"Violação de isolamento multiempresa: tentativa de gravar {entrada.Metadata.ClrType.Name} da empresa {entrada.Entity.EmpresaId} usando sessão da empresa {empresaAtiva}.");
            }
        }
    }
}
