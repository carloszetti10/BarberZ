using System.Security.Claims;
using BarberERP.Api.Compartilhado.Autenticacao;
using BarberERP.Api.Compartilhado.Contexto;
using BarberERP.Api.Compartilhado.Excecoes;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace BarberERP.Tests.Compartilhado;

public class UsuarioLogadoTests
{
    [Fact]
    public void UsuarioLogado_DeveLerClaimsECorrelationIdQuandoAutenticado()
    {
        var claims = new[]
        {
            new Claim(ConstantesAutenticacao.Claims.UsuarioId, "42"),
            new Claim(ConstantesAutenticacao.Claims.EmpresaId, "7"),
            new Claim(ConstantesAutenticacao.Claims.SessaoId, "99"),
            new Claim(ConstantesAutenticacao.Claims.Papel, ConstantesAutenticacao.Papeis.Proprietario)
        };

        var contextoHttp = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(claims, "SessaoCookie"))
        };
        contextoHttp.Request.Headers[ConstantesAutenticacao.CabecalhoCorrelationId] = "req-abc";

        var usuarioLogado = new UsuarioLogado(new HttpContextAccessor { HttpContext = contextoHttp });

        Assert.True(usuarioLogado.EstaAutenticado);
        Assert.Equal(42, usuarioLogado.UsuarioId);
        Assert.Equal(7, usuarioLogado.EmpresaId);
        Assert.Equal(99, usuarioLogado.SessaoId);
        Assert.Equal(ConstantesAutenticacao.Papeis.Proprietario, usuarioLogado.Papel);
        Assert.Equal("req-abc", usuarioLogado.CorrelationId);
    }

    [Fact]
    public void UsuarioLogado_DeveLancarInfraestruturaExcecaoQuandoNaoAutenticado()
    {
        var contextoHttp = new DefaultHttpContext
        {
            TraceIdentifier = "trace-padrao"
        };

        var usuarioLogado = new UsuarioLogado(new HttpContextAccessor { HttpContext = contextoHttp });

        Assert.False(usuarioLogado.EstaAutenticado);
        Assert.Null(usuarioLogado.SessaoId);
        Assert.Equal("trace-padrao", usuarioLogado.CorrelationId);

        Assert.Throws<InfraestruturaExcecao>(() => usuarioLogado.UsuarioId);
        Assert.Throws<InfraestruturaExcecao>(() => usuarioLogado.EmpresaId);
        Assert.Throws<InfraestruturaExcecao>(() => usuarioLogado.Papel);
    }
}
