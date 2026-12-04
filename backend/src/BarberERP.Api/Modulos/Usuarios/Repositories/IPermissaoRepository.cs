using BarberERP.Api.Modulos.Usuarios.Models;

namespace BarberERP.Api.Modulos.Usuarios.Repositories;

/// <summary>
/// Repositório do catálogo global de permissões e exceções individuais por vínculo.
/// </summary>
public interface IPermissaoRepository
{
    Task<List<Permissao>> ListarPermissoesAtivasAsync();
    Task SincronizarCatalogoPermissoesAsync(IEnumerable<Permissao> permissoesCatalogo);
    Task<List<UsuarioPermissao>> ListarExcecoesDoUsuarioAsync(long usuarioEmpresaId, long empresaId);
    Task SalvarExcecoesDoUsuarioAsync(
        long usuarioEmpresaId,
        long empresaId,
        List<(long PermissaoId, bool Concedida, string? Motivo)> excecoes);
}
