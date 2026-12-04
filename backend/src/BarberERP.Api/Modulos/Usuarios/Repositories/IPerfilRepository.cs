using BarberERP.Api.Modulos.Usuarios.Dtos;
using BarberERP.Api.Modulos.Usuarios.Models;

namespace BarberERP.Api.Modulos.Usuarios.Repositories;

/// <summary>
/// Repositório de perfis de acesso por estabelecimento.
/// </summary>
public interface IPerfilRepository
{
    Task<List<Perfil>> ListarTodosDaEmpresaAsync(long empresaId);
    Task<(List<Perfil> Itens, int Total)> ListarPaginadoAsync(long empresaId, FiltroPerfilDto filtro);
    Task<Perfil?> ObterPorIdAsync(long perfilId, long empresaId);
    Task<List<Perfil>> ObterPorIdsAsync(IEnumerable<long> perfilIds, long empresaId);
    Task<bool> ExisteNomeNaEmpresaAsync(long empresaId, string nome, long? ignorarPerfilId = null);
    Task<Perfil> AdicionarAsync(Perfil perfil);
    Task AtualizarAsync(Perfil perfil);
    Task RemoverAsync(Perfil perfil);
    Task<int> ContarUsuariosVinculadosAsync(long perfilId, long empresaId);
    Task<List<long>> ListarPermissaoIdsDoPerfilAsync(long perfilId, long empresaId);
    Task<Dictionary<long, List<string>>> ListarCodigosPermissoesPorPerfisAsync(IEnumerable<long> perfilIds, long empresaId);
    Task AtualizarPermissoesDoPerfilAsync(long perfilId, long empresaId, List<long> permissaoIds);
}
