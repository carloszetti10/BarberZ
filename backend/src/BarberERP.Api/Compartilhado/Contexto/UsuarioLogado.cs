using System.Security.Claims;
using BarberERP.Api.Compartilhado.Autenticacao;
using BarberERP.Api.Compartilhado.Excecoes;
using Microsoft.AspNetCore.Http;

namespace BarberERP.Api.Compartilhado.Contexto;

/// <summary>
/// Lê os dados do usuário e da barbearia ativa a partir da sessão autenticada (HttpContext).
/// </summary>
public class UsuarioLogado : IUsuarioLogado
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UsuarioLogado(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? Usuario => _httpContextAccessor.HttpContext?.User;

    public bool EstaAutenticado
    {
        get
        {
            if (Usuario?.Identity?.IsAuthenticated != true)
                return false;

            var usuarioId = TentarLerId(ConstantesAutenticacao.Claims.UsuarioId);
            if (usuarioId == null)
                return false;

            // AdmSistema pode estar autenticado sem uma barbearia ativa; os demais papéis exigem EmpresaId.
            var papel = Usuario?.FindFirst(ConstantesAutenticacao.Claims.Papel)?.Value;
            if (papel == ConstantesAutenticacao.Papeis.AdmSistema)
                return true;

            return TentarLerId(ConstantesAutenticacao.Claims.EmpresaId) != null;
        }
    }

    public long? SessaoId => TentarLerId(ConstantesAutenticacao.Claims.SessaoId);

    public long UsuarioId
    {
        get
        {
            var usuarioId = TentarLerId(ConstantesAutenticacao.Claims.UsuarioId);
            if (usuarioId == null)
                throw new InfraestruturaExcecao("Usuário não identificado na sessão atual.");

            return usuarioId.Value;
        }
    }

    public long EmpresaId
    {
        get
        {
            var empresaId = TentarLerId(ConstantesAutenticacao.Claims.EmpresaId);
            if (empresaId == null)
                throw new InfraestruturaExcecao("Barbearia ativa não identificada na sessão atual.");

            return empresaId.Value;
        }
    }

    public string Papel
    {
        get
        {
            var papel = Usuario?.FindFirst(ConstantesAutenticacao.Claims.Papel)?.Value;
            if (string.IsNullOrWhiteSpace(papel))
                throw new InfraestruturaExcecao("Papel do usuário não identificado na sessão atual.");

            return papel;
        }
    }

    public string CorrelationId
    {
        get
        {
            var contexto = _httpContextAccessor.HttpContext;
            if (contexto == null)
                return Guid.NewGuid().ToString("N");

            // Usa o X-Correlation-Id enviado na requisição, se existir; caso contrário usa o TraceIdentifier.
            if (contexto.Request.Headers.TryGetValue(ConstantesAutenticacao.CabecalhoCorrelationId, out var valor)
                && !string.IsNullOrWhiteSpace(valor))
            {
                return valor.ToString();
            }

            return contexto.TraceIdentifier;
        }
    }

    private long? TentarLerId(string nomeClaim)
    {
        var valor = Usuario?.FindFirst(nomeClaim)?.Value;

        if (long.TryParse(valor, out var id))
            return id;

        return null;
    }
}
