using BarberERP.Api.Compartilhado.Autenticacao;
using BarberERP.Api.Modulos.Autenticacao.Dtos;
using BarberERP.Api.Modulos.Autenticacao.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace BarberERP.Api.Modulos.Autenticacao.Controllers;

/// <summary>
/// Endpoints HTTP de autenticação (/api/autenticacao).
/// Cuida apenas de HTTP e da gravação/remoção do cookie HttpOnly "barber_sessao".
/// </summary>
[ApiController]
[Route("api/autenticacao")]
[Authorize]
public class AutenticacaoController : ControllerBase
{
    private readonly IAutenticacaoService _autenticacaoService;
    private readonly OpcoesAutenticacao _opcoes;
    private readonly IWebHostEnvironment _ambiente;

    public AutenticacaoController(
        IAutenticacaoService autenticacaoService,
        IOptions<OpcoesAutenticacao> opcoes,
        IWebHostEnvironment ambiente)
    {
        _autenticacaoService = autenticacaoService;
        _opcoes = opcoes.Value;
        _ambiente = ambiente;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> EntrarAsync([FromBody] RequisicaoLoginDto dadosLogin)
    {
        var ip = ObterEnderecoIp();
        var userAgent = Request.Headers.UserAgent.ToString();

        var (resposta, tokenBrutoSessao) = await _autenticacaoService.EntrarAsync(dadosLogin, ip, userAgent);

        if (resposta.LoginConcluido && !string.IsNullOrEmpty(tokenBrutoSessao))
            GravarCookieSessao(tokenBrutoSessao, dadosLogin.ManterConectado);

        return Ok(resposta);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> SairAsync()
    {
        await _autenticacaoService.SairAsync(ObterEnderecoIp());
        RemoverCookieSessao();
        return NoContent();
    }

    [HttpGet("eu")]
    public async Task<IActionResult> ObterUsuarioAtualAsync()
    {
        var usuario = await _autenticacaoService.ObterUsuarioAtualAsync();
        return Ok(usuario);
    }

    [HttpPost("trocar-senha")]
    public async Task<IActionResult> TrocarSenhaAsync([FromBody] TrocarSenhaDto dadosTrocaSenha)
    {
        await _autenticacaoService.TrocarSenhaAsync(dadosTrocaSenha, ObterEnderecoIp());
        return NoContent();
    }

    [HttpGet("sessoes")]
    public async Task<IActionResult> ListarSessoesAtivasAsync()
    {
        var sessoes = await _autenticacaoService.ListarSessoesAtivasAsync();
        return Ok(sessoes);
    }

    [HttpDelete("sessoes/{sessaoId:long}")]
    public async Task<IActionResult> EncerrarSessaoAsync(long sessaoId)
    {
        await _autenticacaoService.EncerrarSessaoAsync(sessaoId, ObterEnderecoIp());
        return NoContent();
    }

    [HttpPost("logout-todas")]
    public async Task<IActionResult> EncerrarTodasSessoesAsync()
    {
        await _autenticacaoService.EncerrarTodasSessoesAsync(ObterEnderecoIp());
        RemoverCookieSessao();
        return NoContent();
    }

    private void GravarCookieSessao(string tokenBruto, bool manterConectado)
    {
        Response.Cookies.Append(ConstantesAutenticacao.NomeCookieSessao, tokenBruto, new CookieOptions
        {
            HttpOnly = true,
            Secure = !_ambiente.IsDevelopment(),
            SameSite = SameSiteMode.Lax,
            Path = "/",
            Expires = manterConectado ? DateTimeOffset.UtcNow.AddDays(_opcoes.SessaoDuracaoMaximaDias) : null
        });
    }

    private void RemoverCookieSessao()
    {
        Response.Cookies.Delete(ConstantesAutenticacao.NomeCookieSessao, new CookieOptions
        {
            HttpOnly = true,
            Secure = !_ambiente.IsDevelopment(),
            SameSite = SameSiteMode.Lax,
            Path = "/"
        });
    }

    private string ObterEnderecoIp()
    {
        return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "desconhecido";
    }
}
