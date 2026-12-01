using BarberERP.Api.Compartilhado.Persistencia;
using BarberERP.Api.Modulos.Autenticacao.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberERP.Api.Modulos.Autenticacao.Repositories;

/// <summary>
/// Repositório responsável por gravar e consultar tentativas de login e eventos de segurança.
/// </summary>
public class RastroSegurancaRepository : IRastroSegurancaRepository
{
    private readonly AppDbContext _context;

    public RastroSegurancaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task RegistrarTentativaLoginAsync(TentativaLogin tentativaLogin)
    {
        await _context.TentativasLogin.AddAsync(tentativaLogin);
        await _context.SaveChangesAsync();
    }

    public async Task<int> ContarFalhasRecentesPorEmailAsync(string hashEmail, DateTime inicioJanelaUtc)
    {
        // Conta falhas seguidas desde o último login bem-sucedido dentro da janela.
        // Assim, um login válido zera imediatamente o contador de bloqueio.
        var ultimoSucesso = await _context.TentativasLogin
            .Where(t => t.HashEmail == hashEmail && t.Sucesso && t.TentadoEm >= inicioJanelaUtc)
            .OrderByDescending(t => t.TentadoEm)
            .Select(t => (DateTime?)t.TentadoEm)
            .FirstOrDefaultAsync();

        var dataInicioContagem = ultimoSucesso ?? inicioJanelaUtc;

        return await _context.TentativasLogin
            .CountAsync(t => t.HashEmail == hashEmail && !t.Sucesso && t.TentadoEm >= dataInicioContagem);
    }

    public async Task<int> ContarTentativasRecentesPorIpAsync(string enderecoIp, DateTime inicioJanelaUtc)
    {
        return await _context.TentativasLogin
            .CountAsync(t => t.EnderecoIp == enderecoIp && t.TentadoEm >= inicioJanelaUtc);
    }

    public async Task RegistrarEventoSegurancaAsync(EventoSeguranca eventoSeguranca)
    {
        await _context.EventosSeguranca.AddAsync(eventoSeguranca);
        await _context.SaveChangesAsync();
    }
}
