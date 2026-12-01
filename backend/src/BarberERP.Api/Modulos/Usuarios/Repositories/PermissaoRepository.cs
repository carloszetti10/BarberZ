using BarberERP.Api.Compartilhado.Persistencia;
using BarberERP.Api.Modulos.Usuarios.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberERP.Api.Modulos.Usuarios.Repositories;

public class PermissaoRepository : IPermissaoRepository
{
    private readonly AppDbContext _context;

    public PermissaoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Permissao>> ListarTodasPermissoesAsync() =>
        await _context.Permissoes
            .OrderBy(p => p.Modulo)
            .ThenBy(p => p.Nome)
            .ToListAsync();

    public async Task GarantirCatalogoPermissoesAsync(List<Permissao> permissoesPadrao)
    {
        var codigosExistentes = await _context.Permissoes
            .Select(p => p.Codigo)
            .ToListAsync();

        var novas = permissoesPadrao
            .Where(p => !codigosExistentes.Contains(p.Codigo))
            .ToList();

        if (novas.Count > 0)
        {
            await _context.Permissoes.AddRangeAsync(novas);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<GrupoPermissao>> ListarGruposDaEmpresaAsync(long empresaId) =>
        await _context.GruposPermissoes
            .Where(g => g.EmpresaId == empresaId)
            .OrderBy(g => g.Nome)
            .ToListAsync();

    public async Task<GrupoPermissao?> ObterGrupoPorIdAsync(long grupoId, long empresaId) =>
        await _context.GruposPermissoes
            .FirstOrDefaultAsync(g => g.Id == grupoId && g.EmpresaId == empresaId);

    public async Task<GrupoPermissao> AdicionarGrupoAsync(GrupoPermissao grupo)
    {
        await _context.GruposPermissoes.AddAsync(grupo);
        await _context.SaveChangesAsync();
        return grupo;
    }

    public async Task<List<long>> ListarPermissaoIdsDoGrupoAsync(long grupoId) =>
        await _context.GrupoPermissoes
            .Where(gp => gp.GrupoId == grupoId)
            .Select(gp => gp.PermissaoId)
            .ToListAsync();

    public async Task AtualizarPermissoesDoGrupoAsync(long grupoId, List<long> permissaoIds)
    {
        var atuais = await _context.GrupoPermissoes
            .Where(gp => gp.GrupoId == grupoId)
            .ToListAsync();

        _context.GrupoPermissoes.RemoveRange(atuais);

        var novos = permissaoIds
            .Distinct()
            .Select(id => new GrupoPermissaoItem { GrupoId = grupoId, PermissaoId = id });

        await _context.GrupoPermissoes.AddRangeAsync(novos);
        await _context.SaveChangesAsync();
    }

    public async Task<List<UsuarioPermissao>> ListarExcecoesDoUsuarioAsync(long usuarioEmpresaId) =>
        await _context.UsuarioPermissoes
            .Where(up => up.UsuarioEmpresaId == usuarioEmpresaId)
            .ToListAsync();

    public async Task SalvarExcecoesDoUsuarioAsync(
        long usuarioEmpresaId,
        List<(long PermissaoId, bool Permitido)> excecoes)
    {
        var atuais = await _context.UsuarioPermissoes
            .Where(up => up.UsuarioEmpresaId == usuarioEmpresaId)
            .ToListAsync();

        _context.UsuarioPermissoes.RemoveRange(atuais);

        var novas = excecoes.Select(e => new UsuarioPermissao
        {
            UsuarioEmpresaId = usuarioEmpresaId,
            PermissaoId = e.PermissaoId,
            Permitido = e.Permitido
        });

        await _context.UsuarioPermissoes.AddRangeAsync(novas);
        await _context.SaveChangesAsync();
    }
}
