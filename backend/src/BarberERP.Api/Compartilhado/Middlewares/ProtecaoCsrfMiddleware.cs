using BarberERP.Api.Compartilhado.Autenticacao;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BarberERP.Api.Compartilhado.Middlewares;

/// <summary>
/// Proteção extra contra CSRF (Cross-Site Request Forgery).
/// Exige o cabeçalho "X-Requested-With: BarberERP" em toda requisição de escrita
/// (POST, PUT, PATCH, DELETE) enviada para "/api".
/// </summary>
public class ProtecaoCsrfMiddleware
{
    private readonly RequestDelegate _proximo;

    public ProtecaoCsrfMiddleware(RequestDelegate proximo)
    {
        _proximo = proximo;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (EhEscritaNaApi(context.Request))
        {
            var temCabecalho = context.Request.Headers.TryGetValue(
                ConstantesAutenticacao.CabecalhoProtecaoCsrf,
                out var valor);

            if (!temCabecalho || valor.ToString() != ConstantesAutenticacao.ValorCabecalhoProtecaoCsrf)
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = StatusCodes.Status403Forbidden,
                    Title = "Requisição bloqueada",
                    Detail = "Cabeçalho de segurança X-Requested-With ausente ou inválido."
                });
                return;
            }
        }

        await _proximo(context);
    }

    private static bool EhEscritaNaApi(HttpRequest request)
    {
        if (!request.Path.StartsWithSegments("/api"))
            return false;

        return HttpMethods.IsPost(request.Method)
            || HttpMethods.IsPut(request.Method)
            || HttpMethods.IsPatch(request.Method)
            || HttpMethods.IsDelete(request.Method);
    }
}
