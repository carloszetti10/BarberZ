using BarberERP.Api.Compartilhado.Persistencia;
using BarberERP.Api.Modulos.Usuarios.Dtos;
using BarberERP.Api.Modulos.Usuarios.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberERP.Api.Modulos.Usuarios.Repositories;

public class PerfilRepository : IPerfilRepository
{
    private readonly AppDbContext _context;

    public PerfilRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Perfil>> ListarTodosDaEmpresaAsync(long empresaId) =>
        await _context.Perfis
            .IgnoreQueryFilters()
            .Include(p => p.Permissoes)
                .ThenInclude(pp => pp.Permissao)
            .Include(p => p.Usuarios)
            .Where(p => p.EmpresaId == empresaId)
            .OrderByDescending(p => p.Sistema)
            .ThenBy(p => p.Nome)
            .ToListAsync();

    public async Task<(List<Perfil> Itens, int Total)> ListarPaginadoAsync(long empresaId, FiltroPerfilDto filtro)
    {
        var query = _context.Perfis
            .IgnoreQueryFilters()
            .Include(p => p.Permissoes)
                .ThenInclude(pp => pp.Permissao)
            .Include(p => p.Usuarios)
            .Where(p => p.EmpresaId == empresaId);

        if (filtro.Ativo.HasValue)
            query = query.Where(p => p.Ativo == filtro.Ativo.Value);

        if (!string.IsNullOrWhiteSpace(filtro.Busca))
        {
            var termo = filtro.Busca.Trim().ToLowerInvariant();
            query = query.Where(p =>
                p.Nome.ToLower().Contains(termo)
                || (p.Descricao != null && p.Descricao.ToLower().Contains(termo)));
        }

        var total = await query.CountAsync();

        var itens = await query
            .OrderByDescending(p => p.Sistema)
            .ThenBy(p => p.Nome)
            .Skip((filtro.Pagina - 1) * filtro.TamanhoPagina)
            .Take(filtro.TamanhoPagina)
            .ToListAsync();

        return (itens, total);
    }

    public async Task<Perfil?> ObterPorIdAsync(long perfilId, long empresaId) =>
        await _context.Perfis
            .IgnoreQueryFilters()
            .Include(p => p.Permissoes)
                .ThenInclude(pp => pp.Permissao)
            .Include(p => p.Usuarios)
            .FirstOrDefaultAsync(p => p.Id == perfilId && p.EmpresaId == empresaId);

    public async Task<List<Perfil>> ObterPorIdsAsync(IEnumerable<long> perfilIds, long empresaId)
    {
        var ids = perfilIds.Distinct().ToList();
        return await _context.Perfis
            .IgnoreQueryFilters()
            .Include(p => p.Permissoes)
                .ThenInclude(pp => pp.Permissao)
            .Where(p => p.EmpresaId == empresaId && ids.Contains(p.Id))
            .ToListAsync();
    }

    public async Task<bool> ExisteNomeNaEmpresaAsync(long empresaId, string nome, long? ignorarPerfilId = null)
    {
        var nomeLower = nome.Trim().ToLowerInvariant();
        return await _context.Perfis
            .IgnoreQueryFilters()
            .AnyAsync(p =>
                p.EmpresaId == empresaId
                && p.Nome.ToLower() == nomeLower
                && (ignorarPerfilId == null || p.Id != ignorarPerfilId.Value));
    }

    public async Task<Perfil> AdicionarAsync(Perfil perfil)
    {
        await _context.Perfis.AddAsync(perfil);
        await _context.SaveChangesAsync();
        return perfil;
    }

    public async Task AtualizarAsync(Perfil perfil)
    {
        perfil.AtualizadoEm = DateTime.UtcNow;
        _context.Perfis.Update(perfil);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Perfil perfil)
    {
        _context.Perfis.Remove(perfil);
        await _context.SaveChangesAsync();
    }

    public async Task<int> ContarUsuariosVinculadosAsync(long perfilId, long empresaId) =>
        await _context.UsuarioPerfis
            .IgnoreQueryFilters()
            .CountAsync(up => up.PerfilId == perfilId && up.EmpresaId == empresaId);

    public async Task<List<long>> ListarPermissaoIdsDoPerfilAsync(long perfilId, long empresaId) =>
        await _context.PerfilPermissoes
            .IgnoreQueryFilters()
            .Where(pp => pp.PerfilId == perfilId && pp.EmpresaId == empresaId)
            .Select(pp => pp.PermissaoId)
            .ToListAsync();

    public async Task<Dictionary<long, List<string>>> ListarCodigosPermissoesPorPerfisAsync(
        IEnumerable<long> perfilIds,
        long empresaId)
    {
        var ids = perfilIds.Distinct().ToList();
        if (ids.Count == 0)
            return new Dictionary<long, List<string>>();

        var itens = await _context.PerfilPermissoes
            .IgnoreQueryFilters()
            .Include(pp => pp.Permissao)
            .Where(pp => pp.EmpresaId == empresaId && ids.Contains(pp.PerfilId) && pp.Permissao.Ativo)
            .Select(pp => new { pp.PerfilId, pp.Permissao.Codigo })
            .ToListAsync();

        return itens
            .GroupBy(x => x.PerfilId)
            .ToDictionary(g => g.Key, g => g.Select(x => x.Codigo).ToList());
    }

    public async Task AtualizarPermissoesDoPerfilAsync(long perfilId, long empresaId, List<long> permissaoIds)
    {
        var atuais = await _context.PerfilPermissoes
            .IgnoreQueryFilters()
            .Where(pp => pp.PerfilId == perfilId && pp.EmpresaId == empresaId)
            .ToListAsync();

        _context.PerfilPermissoes.RemoveRange(atuais);

        var agora = DateTime.UtcNow;
        var novos = permissaoIds
            .Distinct()
            .Select(id => new PerfilPermissao
            {
                EmpresaId = empresaId,
                PerfilId = perfilId,
                PermissaoId = id,
                CriadoEm = agora
            });

        await _context.PerfilPermissoes.AddRangeAsync(novos);
        await _context.SaveChangesAsync();
    }
}
