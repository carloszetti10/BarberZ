using BarberERP.Api.Modulos.Usuarios.Services;
using Microsoft.AspNetCore.Authorization;

namespace BarberERP.Api.Compartilhado.Autorizacao;

/// <summary>
/// Avalia dinamicamente se o usuário atual possui a permissão exigida pelo [RequerPermissao].
/// </summary>
public sealed class PermissaoAuthorizationHandler : AuthorizationHandler<PermissaoRequirement>
{
    private readonly IPermissaoService _permissaoService;

    public PermissaoAuthorizationHandler(IPermissaoService permissaoService)
    {
        _permissaoService = permissaoService;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissaoRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated != true)
            return;

        if (await _permissaoService.UsuarioAtualTemPermissaoAsync(requirement.CodigoPermissao))
            context.Succeed(requirement);
    }
}
