using BarberERP.Api.Modulos.Usuarios.Dtos;
using BarberERP.Api.Modulos.Usuarios.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberERP.Api.Modulos.Usuarios.Controllers;

/// <summary>
/// Endpoints para gerenciar grupos de permissões e exceções individuais da barbearia (/api/permissoes).
/// </summary>
[ApiController]
[Route("api/permissoes")]
[Authorize]
public class PermissoesController : ControllerBase
{
    private readonly IPermissaoService _permissaoService;

    public PermissoesController(IPermissaoService permissaoService)
    {
        _permissaoService = permissaoService;
    }

    [HttpGet("catalogo")]
    public async Task<IActionResult> ListarCatalogoAsync()
    {
        var catalogo = await _permissaoService.ListarCatalogoAsync();
        return Ok(catalogo);
    }

    [HttpGet("grupos")]
    public async Task<IActionResult> ListarGruposAsync()
    {
        var grupos = await _permissaoService.ListarGruposDaEmpresaAsync();
        return Ok(grupos);
    }

    [HttpPut("grupos/{grupoId:long}")]
    public async Task<IActionResult> AtualizarGrupoAsync(long grupoId, [FromBody] AtualizarPermissoesGrupoDto dto)
    {
        await _permissaoService.AtualizarPermissoesDoGrupoAsync(grupoId, dto);
        return NoContent();
    }

    [HttpGet("usuarios/{usuarioEmpresaId:long}")]
    public async Task<IActionResult> ListarPermissoesUsuarioAsync(long usuarioEmpresaId)
    {
        var permissoes = await _permissaoService.ListarPermissoesDoUsuarioAsync(usuarioEmpresaId);
        return Ok(permissoes);
    }

    [HttpPut("usuarios/{usuarioEmpresaId:long}")]
    public async Task<IActionResult> SalvarExcecoesUsuarioAsync(long usuarioEmpresaId, [FromBody] SalvarExcecoesUsuarioDto dto)
    {
        await _permissaoService.SalvarExcecoesDoUsuarioAsync(usuarioEmpresaId, dto);
        return NoContent();
    }
}
