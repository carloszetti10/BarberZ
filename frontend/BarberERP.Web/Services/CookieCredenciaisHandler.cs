using Microsoft.AspNetCore.Components.WebAssembly.Http;

namespace BarberERP.Web.Services;

/// <summary>
/// Garante que todas as chamadas do Blazor WebAssembly para a API enviem:
/// 1. O cookie HttpOnly da sessão (BrowserRequestCredentials.Include)
/// 2. O cabeçalho CSRF exigido pelo backend (X-Requested-With: BarberERP)
/// </summary>
public class CookieCredenciaisHandler : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
        request.Headers.TryAddWithoutValidation("X-Requested-With", "BarberERP");

        return base.SendAsync(request, cancellationToken);
    }
}
