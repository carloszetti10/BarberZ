using Microsoft.AspNetCore.Authorization;

namespace BarberERP.Api.Compartilhado.Autorizacao;

public sealed class PermissaoRequirement : IAuthorizationRequirement
{
    public PermissaoRequirement(string codigoPermissao)
    {
        CodigoPermissao = codigoPermissao;
    }

    public string CodigoPermissao { get; }
}
