using BarberERP.Api.Compartilhado.Comum;
using BarberERP.Api.Modulos.Usuarios.Models;

namespace BarberERP.Api.Modulos.Usuarios.Repositories;

/// <summary>
/// Repositório de usuários e vínculos com estabelecimentos.
/// </summary>
public interface IUsuarioRepository
{
    Task<Usuario?> ObterPorEmailAsync(string emailNormalizado);
    Task<Usuario?> ObterPorIdAsync(long usuarioId);
    Task<List<UsuarioEmpresa>> ListarVinculosAtivosAsync(long usuarioId);
    Task<UsuarioEmpresa?> ObterVinculoAtivoAsync(long usuarioId, long empresaId);
    Task<UsuarioEmpresa?> ObterVinculoPorIdAsync(long usuarioEmpresaId, long empresaId);
    Task<bool> ExisteVinculoNaEmpresaAsync(long usuarioId, long empresaId);
    Task<int> ContarProprietariosAtivosAsync(long empresaId, long? ignorarUsuarioEmpresaId = null);
    Task<(List<UsuarioEmpresa> Itens, int Total)> ListarPaginadoPorEmpresaAsync(long empresaId, FiltroPaginadoDto filtro);
    Task AdicionarUsuarioAsync(Usuario usuario);
    Task AdicionarVinculoAsync(UsuarioEmpresa vinculo);
    Task AtualizarAsync(Usuario usuario);
    Task AtualizarVinculoAsync(UsuarioEmpresa vinculo);
    Task DefinirPerfisDoVinculoAsync(long usuarioEmpresaId, long empresaId, List<long> perfilIds);
    Task RevogarSessoesDoVinculoAsync(long usuarioId, long empresaId);
}
