using System.Net.Http.Json;
using System.Text.Json;
using BarberERP.Web.Models;

namespace BarberERP.Web.Services;

/// <summary>
/// Serviço HTTP do Blazor WebAssembly para cadastro de usuários e gestão de permissões.
/// </summary>
public class UsuariosApiService
{
    private readonly HttpClient _http;

    public UsuariosApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<(ResultadoPaginadoWeb<UsuarioBarbeariaWeb>? Dados, string? Erro)> ListarUsuariosAsync(string? busca = null)
    {
        try
        {
            var url = string.IsNullOrWhiteSpace(busca)
                ? "/api/usuarios?pagina=1&tamanhoPagina=50"
                : $"/api/usuarios?pagina=1&tamanhoPagina=50&busca={Uri.EscapeDataString(busca)}";

            var resp = await _http.GetAsync(url);
            if (!resp.IsSuccessStatusCode)
                return (null, await ExtrairErroAsync(resp));

            return (await resp.Content.ReadFromJsonAsync<ResultadoPaginadoWeb<UsuarioBarbeariaWeb>>(), null);
        }
        catch
        {
            return (null, "Verifique sua conexão e tente novamente.");
        }
    }

    public async Task<(UsuarioBarbeariaWeb? Criado, string? Erro)> CriarUsuarioAsync(CriarUsuarioBarbeariaWeb dto)
    {
        try
        {
            var resp = await _http.PostAsJsonAsync("/api/usuarios", dto);
            if (!resp.IsSuccessStatusCode)
                return (null, await ExtrairErroAsync(resp));

            return (await resp.Content.ReadFromJsonAsync<UsuarioBarbeariaWeb>(), null);
        }
        catch
        {
            return (null, "Verifique sua conexão e tente novamente.");
        }
    }

    public async Task<string?> AtualizarUsuarioAsync(long usuarioEmpresaId, AtualizarUsuarioBarbeariaWeb dto)
    {
        try
        {
            var resp = await _http.PutAsJsonAsync($"/api/usuarios/{usuarioEmpresaId}", dto);
            return resp.IsSuccessStatusCode ? null : await ExtrairErroAsync(resp);
        }
        catch
        {
            return "Verifique sua conexão e tente novamente.";
        }
    }

    public async Task<List<PermissaoSistemaWeb>> ListarCatalogoPermissoesAsync()
    {
        try
        {
            return await _http.GetFromJsonAsync<List<PermissaoSistemaWeb>>("/api/permissoes/catalogo") ?? new();
        }
        catch
        {
            return new();
        }
    }

    public async Task<List<GrupoPermissaoWeb>> ListarGruposAsync()
    {
        try
        {
            return await _http.GetFromJsonAsync<List<GrupoPermissaoWeb>>("/api/permissoes/grupos") ?? new();
        }
        catch
        {
            return new();
        }
    }

    public async Task<string?> SalvarPermissoesGrupoAsync(long grupoId, List<long> permissaoIds)
    {
        try
        {
            var resp = await _http.PutAsJsonAsync($"/api/permissoes/grupos/{grupoId}", new { PermissaoIds = permissaoIds });
            return resp.IsSuccessStatusCode ? null : await ExtrairErroAsync(resp);
        }
        catch
        {
            return "Verifique sua conexão e tente novamente.";
        }
    }

    public async Task<List<PermissaoEfetivaUsuarioWeb>> ListarPermissoesUsuarioAsync(long usuarioEmpresaId)
    {
        try
        {
            return await _http.GetFromJsonAsync<List<PermissaoEfetivaUsuarioWeb>>($"/api/permissoes/usuarios/{usuarioEmpresaId}") ?? new();
        }
        catch
        {
            return new();
        }
    }

    public async Task<string?> SalvarExcecoesUsuarioAsync(long usuarioEmpresaId, List<PermissaoEfetivaUsuarioWeb> itens)
    {
        try
        {
            var payload = new
            {
                Excecoes = itens.Select(i => new { i.PermissaoId, Permitido = i.ExcecaoIndividual }).ToList()
            };
            var resp = await _http.PutAsJsonAsync($"/api/permissoes/usuarios/{usuarioEmpresaId}", payload);
            return resp.IsSuccessStatusCode ? null : await ExtrairErroAsync(resp);
        }
        catch
        {
            return "Verifique sua conexão e tente novamente.";
        }
    }

    private static async Task<string> ExtrairErroAsync(HttpResponseMessage resp)
    {
        try
        {
            var json = await resp.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("detail", out var detail))
            {
                var msg = detail.GetString();
                if (!string.IsNullOrWhiteSpace(msg))
                    return msg;
            }
        }
        catch { }

        return "Não foi possível concluir a operação. Verifique suas permissões ou tente novamente.";
    }
}
