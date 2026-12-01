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
/// Revalida no banco se o usuário (AdmSistema, Proprietario ou Barbeiro) e o vínculo continuam ativos.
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

        var claims = new List<Claim>
        {
            new(ConstantesAutenticacao.Claims.SessaoId, sessao.Id.ToString())
        };

        if (sessao.AdministradorSistemaId != null && sessao.Papel == ConstantesAutenticacao.Papeis.AdmSistema)
        {
            var admAtivo = await _identidade.ValidarAdmSistemaAtivoAsync(sessao.AdministradorSistemaId.Value);
            if (!admAtivo)
                return AuthenticateResult.Fail("Administrador do sistema inativo ou sem permissão.");

            claims.Add(new Claim(ConstantesAutenticacao.Claims.UsuarioId, sessao.AdministradorSistemaId.Value.ToString()));
            claims.Add(new Claim(ConstantesAutenticacao.Claims.Papel, ConstantesAutenticacao.Papeis.AdmSistema));
            claims.Add(new Claim(ClaimTypes.Role, ConstantesAutenticacao.Papeis.AdmSistema));
        }
        else if (sessao.UsuarioId != null && sessao.EmpresaId != null)
        {
            var vinculoAtual = await _identidade.ValidarAcessoSessaoAsync(sessao.UsuarioId.Value, sessao.EmpresaId.Value);
            if (vinculoAtual == null)
                return AuthenticateResult.Fail("Usuário ou vínculo com a barbearia não está mais ativo.");

            claims.Add(new Claim(ConstantesAutenticacao.Claims.UsuarioId, sessao.UsuarioId.Value.ToString()));
            claims.Add(new Claim(ConstantesAutenticacao.Claims.EmpresaId, sessao.EmpresaId.Value.ToString()));
            claims.Add(new Claim(ConstantesAutenticacao.Claims.Papel, vinculoAtual.Papel));
            claims.Add(new Claim(ClaimTypes.Role, vinculoAtual.Papel));
        }
        else
        {
            return AuthenticateResult.Fail("Sessão inconsistente.");
        }

        // Atualiza último acesso no máximo a cada 5 minutos para evitar escrita excessiva no banco.
        if (sessao.UltimoAcessoEm.AddMinutes(5) < agora)
        {
            sessao.UltimoAcessoEm = agora;
            await _sessaoRepository.AtualizarAsync(sessao);
        }

        var identidade = new ClaimsIdentity(claims, NomeEsquema);
        var principal = new ClaimsPrincipal(identidade);
        return AuthenticateResult.Success(new AuthenticationTicket(principal, NomeEsquema));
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
