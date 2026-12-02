using BarberERP.Api.Compartilhado.Autenticacao;
using BarberERP.Api.Compartilhado.Contexto;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BarberERP.Api.Compartilhado.Excecoes;

/// <summary>
/// Intercepta erros não tratados da API e devolve uma resposta JSON padrão (ProblemDetails).
/// - AplicacaoExcecao: devolve 400, 404 ou 409 com a mensagem para o usuário.
/// - Qualquer outro erro (incluindo InfraestruturaExcecao): grava no log e devolve 500 genérico.
/// </summary>
public class TratadorGlobalExcecoes : IExceptionHandler
{
    private readonly ILogger<TratadorGlobalExcecoes> _log;

    public TratadorGlobalExcecoes(ILogger<TratadorGlobalExcecoes> log)
    {
        _log = log;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception ex,
        CancellationToken cancellationToken)
    {
        var usuarioLogado = context.RequestServices.GetService<IUsuarioLogado>();
        var correlationId = usuarioLogado?.CorrelationId ?? context.TraceIdentifier;
        var ehAdmSistema = usuarioLogado?.EstaAutenticado == true
            && usuarioLogado.Papel == ConstantesAutenticacao.Papeis.AdmSistema;
        var empresaId = usuarioLogado?.EstaAutenticado == true && !ehAdmSistema
            ? usuarioLogado.EmpresaId
            : (long?)null;
        var usuarioId = usuarioLogado?.EstaAutenticado == true ? usuarioLogado.UsuarioId : (long?)null;
        var rota = context.Request.Path.Value;

        ProblemDetails resposta;

        if (ex is AplicacaoExcecao erroDeNegocio)
        {
            // Erros de negócio (validação, não encontrado, conflito) mostram a mensagem para o usuário.
            _log.LogWarning(
                "Erro de negócio ({Status}) em {Rota} | EmpresaId={EmpresaId} UsuarioId={UsuarioId} CorrelationId={CorrelationId}: {Mensagem}",
                erroDeNegocio.CodigoStatusHttp, rota, empresaId, usuarioId, correlationId, erroDeNegocio.Message);

            resposta = new ProblemDetails
            {
                Status = erroDeNegocio.CodigoStatusHttp,
                Title = ObterTitulo(erroDeNegocio.CodigoStatusHttp),
                Detail = erroDeNegocio.Message,
                Instance = rota
            };
        }
        else
        {
            // Erros técnicos ou inesperados são gravados completos no log, mas nunca expostos ao cliente.
            _log.LogError(
                ex,
                "Erro interno em {Rota} | EmpresaId={EmpresaId} UsuarioId={UsuarioId} CorrelationId={CorrelationId}",
                rota, empresaId, usuarioId, correlationId);

            resposta = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Erro interno no servidor",
                Detail = "Ocorreu um erro inesperado ao processar a solicitação. Tente novamente mais tarde.",
                Instance = rota
            };
        }

        resposta.Extensions["correlationId"] = correlationId;

        context.Response.StatusCode = resposta.Status ?? StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsJsonAsync(resposta, cancellationToken);

        return true;
    }

    private static string ObterTitulo(int status)
    {
        switch (status)
        {
            case StatusCodes.Status400BadRequest:
                return "Requisição inválida";
            case StatusCodes.Status404NotFound:
                return "Recurso não encontrado";
            case StatusCodes.Status409Conflict:
                return "Conflito de dados";
            default:
                return "Erro de validação";
        }
    }
}
