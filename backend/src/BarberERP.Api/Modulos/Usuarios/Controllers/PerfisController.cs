using BarberERP.Api.Compartilhado.Autorizacao;
using BarberERP.Api.Modulos.Usuarios.Dtos;
using BarberERP.Api.Modulos.Usuarios.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberERP.Api.Modulos.Usuarios.Controllers;

/// <summary>
/// Endpoints para gerenciar perfis de acesso e suas permissões (/api/perfis).
/// </summary>
[ApiController]
[Route("api/perfis")]
[Authorize]
public class PerfisController : ControllerBase
{
    private readonly IPerfilService _perfilService;

    public PerfisController(IPerfilService perfilService)
    {
        _perfilService = perfilService;
    }

    [HttpGet]
    [RequerPermissao(CatalogoPermissoes.PerfisVisualizar)]
    public async Task<IActionResult> ListarPaginadoAsync([FromQuery] FiltroPerfilDto filtro)
    {
        var resultado = await _perfilService.ListarPaginadoAsync(filtro);
        return Ok(resultado);
    }

    [HttpGet("{perfilId:long}")]
    [RequerPermissao(CatalogoPermissoes.PerfisVisualizar)]
    public async Task<IActionResult> ObterPorIdAsync(long perfilId)
    {
        var perfil = await _perfilService.ObterPorIdAsync(perfilId);
        return Ok(perfil);
    }

    [HttpPost]
    [RequerPermissao(CatalogoPermissoes.PerfisGerenciar)]
    public async Task<IActionResult> CriarAsync([FromBody] CriarPerfilDto dto)
    {
        var criado = await _perfilService.CriarAsync(dto);
        return Created($"/api/perfis/{criado.Id}", criado);
    }

    [HttpPut("{perfilId:long}")]
    [RequerPermissao(CatalogoPermissoes.PerfisGerenciar)]
    public async Task<IActionResult> AtualizarAsync(long perfilId, [FromBody] AtualizarPerfilDto dto)
    {
        var atualizado = await _perfilService.AtualizarAsync(perfilId, dto);
        return Ok(atualizado);
    }

    [HttpDelete("{perfilId:long}")]
    [RequerPermissao(CatalogoPermissoes.PerfisGerenciar)]
    public async Task<IActionResult> ExcluirAsync(long perfilId)
    {
        await _perfilService.ExcluirAsync(perfilId);
        return NoContent();
    }

    [HttpPut("{perfilId:long}/permissoes")]
    [RequerPermissao(CatalogoPermissoes.PerfisGerenciar)]
    public async Task<IActionResult> DefinirPermissoesAsync(long perfilId, [FromBody] DefinirPermissoesPerfilDto dto)
    {
        await _perfilService.DefinirPermissoesAsync(perfilId, dto);
        return NoContent();
    }
}
