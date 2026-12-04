using BarberERP.Api.Compartilhado.Autorizacao;
using BarberERP.Api.Modulos.Usuarios.Dtos;
using BarberERP.Api.Modulos.Usuarios.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberERP.Api.Modulos.Usuarios.Controllers;

/// <summary>
/// Endpoints para consultar o catálogo global de permissões e gerenciar exceções por usuário.
/// </summary>
[ApiController]
[Authorize]
public class PermissoesController : ControllerBase
{
    private readonly IPermissaoService _permissaoService;

    public PermissoesController(IPermissaoService permissaoService)
    {
        _permissaoService = permissaoService;
    }

    [HttpGet("api/permissoes")]
    [RequerPermissao(CatalogoPermissoes.PerfisVisualizar)]
    public async Task<IActionResult> ListarCatalogoAsync()
    {
        var catalogo = await _permissaoService.ListarCatalogoAsync();
        return Ok(catalogo);
    }

    [HttpGet("api/usuarios/{usuarioEmpresaId:long}/permissoes")]
    [RequerPermissao(CatalogoPermissoes.UsuariosVisualizar)]
    public async Task<IActionResult> ListarPermissoesUsuarioAsync(long usuarioEmpresaId)
    {
        var permissoes = await _permissaoService.ListarPermissoesDoUsuarioAsync(usuarioEmpresaId);
        return Ok(permissoes);
    }

    [HttpPut("api/usuarios/{usuarioEmpresaId:long}/permissoes")]
    [RequerPermissao(CatalogoPermissoes.UsuariosPermissoesGerenciar)]
    public async Task<IActionResult> SalvarExcecoesUsuarioAsync(long usuarioEmpresaId, [FromBody] SalvarExcecoesUsuarioDto dto)
    {
        await _permissaoService.SalvarExcecoesDoUsuarioAsync(usuarioEmpresaId, dto);
        return NoContent();
    }
}
