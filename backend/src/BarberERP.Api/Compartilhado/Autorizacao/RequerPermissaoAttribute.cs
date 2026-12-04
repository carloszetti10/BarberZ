using Microsoft.AspNetCore.Authorization;

namespace BarberERP.Api.Compartilhado.Autorizacao;

/// <summary>
/// Exige que o usuário autenticado possua a permissão informada (verificada via IPermissaoService).
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class RequerPermissaoAttribute : AuthorizeAttribute
{
    public const string PrefixoPolitica = "Permissao:";

    public RequerPermissaoAttribute(string codigoPermissao)
    {
        CodigoPermissao = codigoPermissao;
        Policy = $"{PrefixoPolitica}{codigoPermissao}";
    }

    public string CodigoPermissao { get; }
}
