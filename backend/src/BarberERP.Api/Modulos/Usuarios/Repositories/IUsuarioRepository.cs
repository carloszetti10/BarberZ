using BarberERP.Api.Modulos.Usuarios.Models;

namespace BarberERP.Api.Modulos.Usuarios.Repositories;

/// <summary>
/// Repositório de usuários e vínculos com barbearias.
/// </summary>
public interface IUsuarioRepository
{
    Task<Usuario?> ObterPorEmailAsync(string emailNormalizado);
    Task<Usuario?> ObterPorIdAsync(long usuarioId);
    Task<List<UsuarioEmpresa>> ListarVinculosAtivosAsync(long usuarioId);
    Task<UsuarioEmpresa?> ObterVinculoAtivoAsync(long usuarioId, long empresaId);
    Task AtualizarAsync(Usuario usuario);
}
