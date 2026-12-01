using System.Net.Http.Json;
using System.Text.Json;
using BarberERP.Web.Models;

namespace BarberERP.Web.Services;

/// <summary>
/// Comunica o Blazor WebAssembly com a API /api/autenticacao usando cookie HttpOnly.
/// </summary>
public class AutenticacaoApiService
{
    private readonly HttpClient _http;

    public AutenticacaoApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<(RespostaLoginWeb? Resposta, string? Erro)> EntrarAsync(RequisicaoLoginWeb dadosLogin)
    {
        try
        {
            var respostaHttp = await _http.PostAsJsonAsync("/api/autenticacao/login", dadosLogin);

            if (respostaHttp.IsSuccessStatusCode)
            {
                var dados = await respostaHttp.Content.ReadFromJsonAsync<RespostaLoginWeb>();
                return (dados, null);
            }

            return (null, await ExtrairMensagemErroAsync(respostaHttp));
        }
        catch
        {
            return (null, "Verifique sua conexão ou os dados informados e tente novamente.");
        }
    }

    public async Task<UsuarioAutenticadoWeb?> ObterUsuarioAtualAsync()
    {
        try
        {
            var respostaHttp = await _http.GetAsync("/api/autenticacao/eu");
            if (!respostaHttp.IsSuccessStatusCode)
                return null;

            return await respostaHttp.Content.ReadFromJsonAsync<UsuarioAutenticadoWeb>();
        }
        catch
        {
            return null;
        }
    }

    public async Task SairAsync()
    {
        try
        {
            await _http.PostAsync("/api/autenticacao/logout", null);
        }
        catch
        {
            // Mesmo se houver falha de rede, o redirecionamento para o login limpa o estado local.
        }
    }

    private static async Task<string> ExtrairMensagemErroAsync(HttpResponseMessage respostaHttp)
    {
        try
        {
            var json = await respostaHttp.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);

            if (doc.RootElement.TryGetProperty("detail", out var detail))
            {
                var texto = detail.GetString();
                if (!string.IsNullOrWhiteSpace(texto))
                    return texto;
            }
        }
        catch
        {
            // Se não vier JSON ProblemDetails, usa a mensagem padrão abaixo.
        }

        return "Verifique sua conexão ou os dados informados e tente novamente.";
    }
}
