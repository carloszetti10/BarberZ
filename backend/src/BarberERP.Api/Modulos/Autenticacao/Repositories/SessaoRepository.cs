using BarberERP.Api.Compartilhado.Persistencia;
using BarberERP.Api.Modulos.Autenticacao.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberERP.Api.Modulos.Autenticacao.Repositories;

/// <summary>
/// Repositório responsável por consultar e gravar sessões na tabela "sessao".
/// </summary>
public class SessaoRepository : ISessaoRepository
{
    private readonly AppDbContext _context;

    public SessaoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Sessao?> ObterPorHashTokenAsync(string hashToken)
    {
        return await _context.Sessoes
            .FirstOrDefaultAsync(s => s.HashToken == hashToken);
    }

    public async Task<Sessao?> ObterPorIdAsync(long sessaoId)
    {
        return await _context.Sessoes
            .FirstOrDefaultAsync(s => s.Id == sessaoId);
    }

    public async Task<List<Sessao>> ListarSessoesAtivasDoUsuarioAsync(
        long usuarioId,
        DateTime dataReferenciaUtc,
        bool ehAdmSistema = false)
    {
        return await _context.Sessoes
            .Where(s => (ehAdmSistema ? s.AdministradorSistemaId == usuarioId : s.UsuarioId == usuarioId)
                        && s.RevogadaEm == null
                        && s.ExpiraEm > dataReferenciaUtc)
            .OrderByDescending(s => s.UltimoAcessoEm)
            .ToListAsync();
    }

    public async Task AdicionarAsync(Sessao novaSessao)
    {
        await _context.Sessoes.AddAsync(novaSessao);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Sessao sessao)
    {
        _context.Sessoes.Update(sessao);
        await _context.SaveChangesAsync();
    }

    public async Task RevogarSessoesDoUsuarioAsync(
        long usuarioId,
        DateTime dataRevogacaoUtc,
        long? sessaoIdParaManter = null,
        bool ehAdmSistema = false)
    {
        var sessoesAtivas = await _context.Sessoes
            .Where(s => (ehAdmSistema ? s.AdministradorSistemaId == usuarioId : s.UsuarioId == usuarioId)
                        && s.RevogadaEm == null)
            .ToListAsync();

        foreach (var sessao in sessoesAtivas)
        {
            if (sessaoIdParaManter != null && sessao.Id == sessaoIdParaManter.Value)
                continue;

            sessao.RevogadaEm = dataRevogacaoUtc;
        }

        await _context.SaveChangesAsync();
    }
}
