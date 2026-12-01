using BarberERP.Api.Compartilhado.Persistencia;
using BarberERP.Api.Modulos.Usuarios.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberERP.Api.Modulos.Usuarios.Repositories;

/// <summary>
/// Implementação do repositório de usuários via AppDbContext.
/// </summary>
public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _context;

    public UsuarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> ObterPorEmailAsync(string emailNormalizado)
    {
        return await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Email == emailNormalizado);
    }

    public async Task<Usuario?> ObterPorIdAsync(long usuarioId)
    {
        return await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Id == usuarioId);
    }

    public async Task<List<UsuarioEmpresa>> ListarVinculosAtivosAsync(long usuarioId)
    {
        return await _context.UsuarioEmpresas
            .Include(ue => ue.Empresa)
            .Where(ue => ue.UsuarioId == usuarioId && ue.Ativo && ue.Empresa.Ativa)
            .ToListAsync();
    }

    public async Task<UsuarioEmpresa?> ObterVinculoAtivoAsync(long usuarioId, long empresaId)
    {
        return await _context.UsuarioEmpresas
            .Include(ue => ue.Empresa)
            .Include(ue => ue.Usuario)
            .FirstOrDefaultAsync(ue =>
                ue.UsuarioId == usuarioId
                && ue.EmpresaId == empresaId
                && ue.Ativo
                && ue.Usuario.Ativo
                && ue.Empresa.Ativa);
    }

    public async Task AtualizarAsync(Usuario usuario)
    {
        _context.Usuarios.Update(usuario);
        await _context.SaveChangesAsync();
    }
}
