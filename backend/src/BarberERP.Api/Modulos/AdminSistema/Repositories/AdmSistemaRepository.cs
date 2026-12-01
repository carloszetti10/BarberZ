using BarberERP.Api.Compartilhado.Persistencia;
using BarberERP.Api.Modulos.AdminSistema.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberERP.Api.Modulos.AdminSistema.Repositories;

public class AdmSistemaRepository : IAdmSistemaRepository
{
    private readonly AppDbContext _context;

    public AdmSistemaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<AdministradorSistema?> ObterPorEmailAsync(string emailNormalizado) =>
        await _context.AdministradoresSistema.FirstOrDefaultAsync(a => a.Email == emailNormalizado);

    public async Task<AdministradorSistema?> ObterPorIdAsync(long admId) =>
        await _context.AdministradoresSistema.FirstOrDefaultAsync(a => a.Id == admId);

    public async Task AtualizarAsync(AdministradorSistema adm)
    {
        _context.AdministradoresSistema.Update(adm);
        await _context.SaveChangesAsync();
    }
}
