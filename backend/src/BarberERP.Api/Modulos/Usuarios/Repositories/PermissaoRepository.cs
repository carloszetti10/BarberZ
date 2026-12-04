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

    public async Task<List<Permissao>> ListarPermissoesAtivasAsync() =>
        await _context.Permissoes
            .Where(p => p.Ativo)
            .OrderBy(p => p.Modulo)
            .ThenBy(p => p.Nome)
            .ToListAsync();

    public async Task SincronizarCatalogoPermissoesAsync(IEnumerable<Permissao> permissoesCatalogo)
    {
        var definicoes = permissoesCatalogo.ToList();
        var codigosCatalogo = definicoes.Select(d => d.Codigo).ToHashSet();

        var existentes = await _context.Permissoes.ToListAsync();
        var porCodigo = existentes.ToDictionary(p => p.Codigo, StringComparer.OrdinalIgnoreCase);
        var alterou = false;

        foreach (var def in definicoes)
        {
            if (porCodigo.TryGetValue(def.Codigo, out var existente))
            {
                if (existente.Nome != def.Nome || existente.Modulo != def.Modulo || existente.Descricao != def.Descricao || !existente.Ativo)
                {
                    existente.Nome = def.Nome;
                    existente.Modulo = def.Modulo;
                    existente.Descricao = def.Descricao;
                    existente.Ativo = true;
                    alterou = true;
                }
            }
            else
            {
                await _context.Permissoes.AddAsync(new Permissao
                {
                    Codigo = def.Codigo,
                    Nome = def.Nome,
                    Modulo = def.Modulo,
                    Descricao = def.Descricao,
                    Ativo = true
                });
                alterou = true;
            }
        }

        foreach (var existente in existentes.Where(p => !codigosCatalogo.Contains(p.Codigo) && p.Ativo))
        {
            existente.Ativo = false;
            alterou = true;
        }

        if (alterou)
            await _context.SaveChangesAsync();
    }

    public async Task<List<UsuarioPermissao>> ListarExcecoesDoUsuarioAsync(long usuarioEmpresaId, long empresaId) =>
        await _context.UsuarioPermissoes
            .IgnoreQueryFilters()
            .Where(up => up.UsuarioEmpresaId == usuarioEmpresaId && up.EmpresaId == empresaId)
            .ToListAsync();

    public async Task SalvarExcecoesDoUsuarioAsync(
        long usuarioEmpresaId,
        long empresaId,
        List<(long PermissaoId, bool Concedida, string? Motivo)> excecoes)
    {
        var atuais = await _context.UsuarioPermissoes
            .IgnoreQueryFilters()
            .Where(up => up.UsuarioEmpresaId == usuarioEmpresaId && up.EmpresaId == empresaId)
            .ToListAsync();

        _context.UsuarioPermissoes.RemoveRange(atuais);

        var agora = DateTime.UtcNow;
        var novas = excecoes.Select(e => new UsuarioPermissao
        {
            EmpresaId = empresaId,
            UsuarioEmpresaId = usuarioEmpresaId,
            PermissaoId = e.PermissaoId,
            Concedida = e.Concedida,
            Motivo = e.Motivo,
            CriadoEm = agora
        });

        await _context.UsuarioPermissoes.AddRangeAsync(novas);
        await _context.SaveChangesAsync();
    }
}
