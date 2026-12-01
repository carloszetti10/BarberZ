using System.Security.Claims;
using System.Text.Encodings.Web;
using BarberERP.Api.Modulos.Autenticacao.Models;
using BarberERP.Api.Modulos.Autenticacao.Repositories;
using BarberERP.Api.Modulos.Autenticacao.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BarberERP.Api.Compartilhado.Autenticacao;

/// <summary>
/// Esquema de autenticação oficial da API baseado no cookie HttpOnly "barber_sessao".
/// Substitui a necessidade de setar o usuário manualmente em middleware e garante respostas 401/403 corretas com [Authorize].
/// Também revalida se o usuário e o vínculo com a barbearia continuam ativos no banco.
/// </summary>
public class AutenticacaoCookieHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string NomeEsquema = "CookieSessao";

    private readonly ISessaoRepository _sessaoRepository;
    private readonly IProvedorIdentidadeAutenticacao _identidade;
    private readonly OpcoesAutenticacao _opcoesAutenticacao;

    public AutenticacaoCookieHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ISessaoRepository sessaoRepository,
        IProvedorIdentidadeAutenticacao identidade,
        IOptions<OpcoesAutenticacao> opcoesAutenticacao)
        : base(options, logger, encoder)
    {
        _sessaoRepository = sessaoRepository;
        _identidade = identidade;
        _opcoesAutenticacao = opcoesAutenticacao.Value;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Cookies.TryGetValue(ConstantesAutenticacao.NomeCookieSessao, out var tokenBruto)
            || string.IsNullOrWhiteSpace(tokenBruto))
        {
            return AuthenticateResult.NoResult();
        }

        var agora = DateTime.UtcNow;
        var hashToken = GeradorTokenSessao.CalcularHash(tokenBruto);
        var sessao = await _sessaoRepository.ObterPorHashTokenAsync(hashToken);

        if (sessao == null || !SessaoEstaValida(sessao, agora))
            return AuthenticateResult.Fail("Sessão inválida ou expirada.");

        // Revalida no banco se o usuário, a barbearia e o vínculo continuam ativos (e lê o papel atual).
        var vinculoAtual = await _identidade.ValidarAcessoSessaoAsync(sessao.UsuarioId, sessao.EmpresaId);
        if (vinculoAtual == null)
            return AuthenticateResult.Fail("Usuário ou vínculo com a barbearia não está mais ativo.");

        // Atualiza último acesso no máximo a cada 5 minutos para evitar escrita excessiva no banco.
        if (sessao.UltimoAcessoEm.AddMinutes(5) < agora)
        {
            sessao.UltimoAcessoEm = agora;
            await _sessaoRepository.AtualizarAsync(sessao);
        }

        var claims = new[]
        {
            new Claim(ConstantesAutenticacao.Claims.UsuarioId, sessao.UsuarioId.ToString()),
            new Claim(ConstantesAutenticacao.Claims.EmpresaId, sessao.EmpresaId.ToString()),
            new Claim(ConstantesAutenticacao.Claims.SessaoId, sessao.Id.ToString()),
            new Claim(ConstantesAutenticacao.Claims.Papel, vinculoAtual.Papel),
            new Claim(ClaimTypes.Role, vinculoAtual.Papel)
        };

        var identidade = new ClaimsIdentity(claims, NomeEsquema);
        var principal = new ClaimsPrincipal(identidade);
        var ticket = new AuthenticationTicket(principal, NomeEsquema);

        return AuthenticateResult.Success(ticket);
    }

    private bool SessaoEstaValida(Sessao sessao, DateTime agoraUtc)
    {
        if (sessao.RevogadaEm != null)
            return false;

        if (sessao.ExpiraEm <= agoraUtc)
            return false;

        if (sessao.UltimoAcessoEm.AddDays(_opcoesAutenticacao.SessaoInatividadeDias) <= agoraUtc)
            return false;

        return true;
    }
}
