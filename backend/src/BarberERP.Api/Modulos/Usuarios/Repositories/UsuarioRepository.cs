using BarberERP.Api.Compartilhado.Autenticacao;
using BarberERP.Api.Compartilhado.Comum;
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

    public async Task<Usuario?> ObterPorEmailAsync(string emailNormalizado) =>
        await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == emailNormalizado);

    public async Task<Usuario?> ObterPorIdAsync(long usuarioId) =>
        await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == usuarioId);

    public async Task<List<UsuarioEmpresa>> ListarVinculosAtivosAsync(long usuarioId) =>
        await _context.UsuarioEmpresas
            .Include(ue => ue.Empresa)
            .Include(ue => ue.Perfis)
                .ThenInclude(up => up.Perfil)
            .Where(ue => ue.UsuarioId == usuarioId && ue.Ativo && ue.Empresa.Ativa)
            .ToListAsync();

    public async Task<UsuarioEmpresa?> ObterVinculoAtivoAsync(long usuarioId, long empresaId) =>
        await _context.UsuarioEmpresas
            .Include(ue => ue.Empresa)
            .Include(ue => ue.Usuario)
            .Include(ue => ue.Perfis)
                .ThenInclude(up => up.Perfil)
            .FirstOrDefaultAsync(ue =>
                ue.UsuarioId == usuarioId
                && ue.EmpresaId == empresaId
                && ue.Ativo
                && ue.Usuario.Ativo
                && ue.Empresa.Ativa);

    public async Task<UsuarioEmpresa?> ObterVinculoPorIdAsync(long usuarioEmpresaId, long empresaId) =>
        await _context.UsuarioEmpresas
            .Include(ue => ue.Usuario)
            .Include(ue => ue.Perfis)
                .ThenInclude(up => up.Perfil)
            .FirstOrDefaultAsync(ue => ue.Id == usuarioEmpresaId && ue.EmpresaId == empresaId);

    public async Task<bool> ExisteVinculoNaEmpresaAsync(long usuarioId, long empresaId) =>
        await _context.UsuarioEmpresas
            .AnyAsync(ue => ue.UsuarioId == usuarioId && ue.EmpresaId == empresaId);

    public async Task<int> ContarProprietariosAtivosAsync(long empresaId, long? ignorarUsuarioEmpresaId = null) =>
        await _context.UsuarioEmpresas
            .Where(ue =>
                ue.EmpresaId == empresaId
                && ue.Ativo
                && ue.Usuario.Ativo
                && (ignorarUsuarioEmpresaId == null || ue.Id != ignorarUsuarioEmpresaId.Value)
                && ue.Perfis.Any(up => up.Perfil.Ativo && up.Perfil.Codigo == ConstantesAutenticacao.CodigosPerfil.Proprietario))
            .CountAsync();

    public async Task<(List<UsuarioEmpresa> Itens, int Total)> ListarPaginadoPorEmpresaAsync(
        long empresaId,
        FiltroPaginadoDto filtro)
    {
        var query = _context.UsuarioEmpresas
            .Include(ue => ue.Usuario)
            .Include(ue => ue.Perfis)
                .ThenInclude(up => up.Perfil)
            .Where(ue => ue.EmpresaId == empresaId);

        if (!string.IsNullOrWhiteSpace(filtro.Busca))
        {
            var termo = filtro.Busca.Trim().ToLowerInvariant();
            query = query.Where(ue =>
                ue.Usuario.Nome.ToLower().Contains(termo)
                || ue.Usuario.Email.ToLower().Contains(termo));
        }

        var total = await query.CountAsync();

        var desc = string.Equals(filtro.Direcao, "desc", StringComparison.OrdinalIgnoreCase);
        query = desc
            ? query.OrderByDescending(ue => ue.Usuario.Nome).ThenByDescending(ue => ue.Id)
            : query.OrderBy(ue => ue.Usuario.Nome).ThenBy(ue => ue.Id);

        var itens = await query
            .Skip((filtro.Pagina - 1) * filtro.TamanhoPagina)
            .Take(filtro.TamanhoPagina)
            .ToListAsync();

        return (itens, total);
    }

    public async Task AdicionarUsuarioAsync(Usuario usuario)
    {
        await _context.Usuarios.AddAsync(usuario);
        await _context.SaveChangesAsync();
    }

    public async Task AdicionarVinculoAsync(UsuarioEmpresa vinculo)
    {
        await _context.UsuarioEmpresas.AddAsync(vinculo);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Usuario usuario)
    {
        _context.Usuarios.Update(usuario);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarVinculoAsync(UsuarioEmpresa vinculo)
    {
        vinculo.AtualizadoEm = DateTime.UtcNow;
        _context.UsuarioEmpresas.Update(vinculo);
        await _context.SaveChangesAsync();
    }

    public async Task DefinirPerfisDoVinculoAsync(long usuarioEmpresaId, long empresaId, List<long> perfilIds)
    {
        var atuais = await _context.UsuarioPerfis
            .IgnoreQueryFilters()
            .Where(up => up.UsuarioEmpresaId == usuarioEmpresaId && up.EmpresaId == empresaId)
            .ToListAsync();

        _context.UsuarioPerfis.RemoveRange(atuais);

        var novos = perfilIds.Distinct().Select(perfilId => new UsuarioPerfil
        {
            EmpresaId = empresaId,
            UsuarioEmpresaId = usuarioEmpresaId,
            PerfilId = perfilId,
            CriadoEm = DateTime.UtcNow
        });

        await _context.UsuarioPerfis.AddRangeAsync(novos);
        await _context.SaveChangesAsync();
    }

    public async Task RevogarSessoesDoVinculoAsync(long usuarioId, long empresaId)
    {
        var agora = DateTime.UtcNow;
        var sessoes = await _context.Sessoes
            .Where(s => s.UsuarioId == usuarioId && s.EmpresaId == empresaId && s.RevogadaEm == null)
            .ToListAsync();

        if (sessoes.Count == 0)
            return;

        foreach (var sessao in sessoes)
            sessao.RevogadaEm = agora;

        await _context.SaveChangesAsync();
    }
}
