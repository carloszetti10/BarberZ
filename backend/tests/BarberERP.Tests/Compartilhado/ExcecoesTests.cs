using System.Text.Json;
using BarberERP.Api.Compartilhado.Contexto;
using BarberERP.Api.Compartilhado.Excecoes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace BarberERP.Tests.Compartilhado;

public class ExcecoesTests
{
    [Fact]
    public void AplicacaoExcecao_DeveDefinirStatusCorretoNosAtalhos()
    {
        var dadoInvalido = AplicacaoExcecao.DadoInvalido("Nome obrigatório");
        var naoEncontrado = AplicacaoExcecao.NaoEncontrado("Cliente não encontrado");
        var conflito = AplicacaoExcecao.Conflito("Horário ocupado");

        Assert.Equal(StatusCodes.Status400BadRequest, dadoInvalido.CodigoStatusHttp);
        Assert.Equal(StatusCodes.Status404NotFound, naoEncontrado.CodigoStatusHttp);
        Assert.Equal(StatusCodes.Status409Conflict, conflito.CodigoStatusHttp);
    }

    [Fact]
    public async Task TratadorGlobalExcecoes_DeveRetornarStatusEMensagemParaAplicacaoExcecao()
    {
        var tratador = new TratadorGlobalExcecoes(NullLogger<TratadorGlobalExcecoes>.Instance);
        var contextoHttp = CriarContextoHttpComUsuario(empresaId: 10, usuarioId: 5, correlationId: "corr-123");
        var excecao = AplicacaoExcecao.Conflito("Horário já está reservado.");

        var tratado = await tratador.TryHandleAsync(contextoHttp, excecao, CancellationToken.None);
        var problema = await LerProblemDetailsAsync(contextoHttp);

        Assert.True(tratado);
        Assert.Equal(StatusCodes.Status409Conflict, contextoHttp.Response.StatusCode);
        Assert.Equal("Horário já está reservado.", problema.Detail);
        Assert.Equal("corr-123", problema.Extensions["correlationId"]?.ToString());
    }

    [Fact]
    public async Task TratadorGlobalExcecoes_DeveOcultarDetalheTecnicoEmInfraestruturaExcecao()
    {
        var tratador = new TratadorGlobalExcecoes(NullLogger<TratadorGlobalExcecoes>.Instance);
        var contextoHttp = CriarContextoHttpComUsuario(empresaId: 10, usuarioId: 5, correlationId: "corr-500");
        var excecao = new InfraestruturaExcecao("Falha de conexão com PostgreSQL na porta 5432");

        var tratado = await tratador.TryHandleAsync(contextoHttp, excecao, CancellationToken.None);
        var problema = await LerProblemDetailsAsync(contextoHttp);

        Assert.True(tratado);
        Assert.Equal(StatusCodes.Status500InternalServerError, contextoHttp.Response.StatusCode);
        Assert.DoesNotContain("PostgreSQL", problema.Detail);
        Assert.Equal("Erro interno no servidor", problema.Title);
        Assert.Equal("corr-500", problema.Extensions["correlationId"]?.ToString());
    }

    private static DefaultHttpContext CriarContextoHttpComUsuario(long empresaId, long usuarioId, string correlationId)
    {
        var servicos = new ServiceCollection();
        servicos.AddSingleton<IUsuarioLogado>(new UsuarioLogadoFalso(empresaId, usuarioId, correlationId));

        var contextoHttp = new DefaultHttpContext
        {
            RequestServices = servicos.BuildServiceProvider()
        };
        contextoHttp.Request.Path = "/api/agendamentos";
        contextoHttp.Response.Body = new MemoryStream();

        return contextoHttp;
    }

    private static async Task<ProblemDetails> LerProblemDetailsAsync(HttpContext contextoHttp)
    {
        contextoHttp.Response.Body.Position = 0;
        var problema = await JsonSerializer.DeserializeAsync<ProblemDetails>(contextoHttp.Response.Body);
        Assert.NotNull(problema);
        return problema!;
    }

    private sealed class UsuarioLogadoFalso(long empresaId, long usuarioId, string correlationId) : IUsuarioLogado
    {
        public bool EstaAutenticado => true;
        public long? SessaoId => 1;
        public long UsuarioId => usuarioId;
        public long EmpresaId => empresaId;
        public string Papel => "Proprietario";
        public string CorrelationId => correlationId;
    }
}
