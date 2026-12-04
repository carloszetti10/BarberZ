using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace BarberERP.Api.Compartilhado.Autorizacao;

/// <summary>
/// Provedor dinâmico de políticas para o formato "Permissao:{codigo}".
/// </summary>
public sealed class ProvedorPoliticasPermissao : DefaultAuthorizationPolicyProvider
{
    public ProvedorPoliticasPermissao(IOptions<AuthorizationOptions> options) : base(options)
    {
    }

    public override Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (policyName.StartsWith(RequerPermissaoAttribute.PrefixoPolitica, StringComparison.Ordinal))
        {
            var codigo = policyName[RequerPermissaoAttribute.PrefixoPolitica.Length..];
            var policy = new AuthorizationPolicyBuilder()
                .AddRequirements(new PermissaoRequirement(codigo))
                .Build();
            return Task.FromResult<AuthorizationPolicy?>(policy);
        }

        return base.GetPolicyAsync(policyName);
    }
}
