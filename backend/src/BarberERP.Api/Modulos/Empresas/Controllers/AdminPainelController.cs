using BarberERP.Api.Modulos.Empresas.Dtos;
using BarberERP.Api.Modulos.Empresas.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberERP.Api.Modulos.Empresas.Controllers;

/// <summary>
/// Endpoints do Painel Master (/api/admin) exclusivos do Administrador do Sistema.
/// </summary>
[ApiController]
[Route("api/admin")]
[Authorize(Policy = "SomenteAdmSistema")]
public class AdminPainelController : ControllerBase
{
    private readonly IEmpresaService _empresaService;

    public AdminPainelController(IEmpresaService empresaService)
    {
        _empresaService = empresaService;
    }

    [HttpGet("painel")]
    public async Task<IActionResult> ObterPainelAsync()
    {
        var painel = await _empresaService.ObterPainelAsync();
        return Ok(painel);
    }

    [HttpPost("empresas")]
    public async Task<IActionResult> CriarEmpresaAsync([FromBody] SalvarEmpresaMasterDto dto)
    {
        var criada = await _empresaService.CriarEmpresaAsync(dto);
        return Created($"/api/admin/empresas/{criada.Id}", criada);
    }

    [HttpPut("empresas/{id:long}")]
    public async Task<IActionResult> AtualizarEmpresaAsync(long id, [FromBody] SalvarEmpresaMasterDto dto)
    {
        var atualizada = await _empresaService.AtualizarEmpresaAsync(id, dto);
        return Ok(atualizada);
    }

    [HttpDelete("empresas/{id:long}")]
    public async Task<IActionResult> ExcluirEmpresaAsync(long id)
    {
        await _empresaService.ExcluirEmpresaAsync(id);
        return NoContent();
    }

    [HttpPost("usuarios")]
    public async Task<IActionResult> CriarUsuarioAsync([FromBody] CriarUsuarioMasterDto dto)
    {
        var criado = await _empresaService.CriarUsuarioMasterAsync(dto);
        return Created($"/api/admin/usuarios/{criado.UsuarioEmpresaId}", criado);
    }
}
