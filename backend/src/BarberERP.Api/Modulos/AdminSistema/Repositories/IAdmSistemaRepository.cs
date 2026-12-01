using BarberERP.Api.Modulos.AdminSistema.Models;

namespace BarberERP.Api.Modulos.AdminSistema.Repositories;

/// <summary>
/// Repositório exclusivo da tabela "administradores_sistema".
/// </summary>
public interface IAdmSistemaRepository
{
    Task<AdministradorSistema?> ObterPorEmailAsync(string emailNormalizado);
    Task<AdministradorSistema?> ObterPorIdAsync(long admId);
    Task AtualizarAsync(AdministradorSistema adm);
}
