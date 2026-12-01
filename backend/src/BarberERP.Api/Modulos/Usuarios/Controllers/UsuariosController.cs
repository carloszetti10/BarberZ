using BarberERP.Api.Compartilhado.Comum;
using BarberERP.Api.Modulos.Usuarios.Dtos;
using BarberERP.Api.Modulos.Usuarios.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberERP.Api.Modulos.Usuarios.Controllers;

/// <summary>
/// Endpoints de cadastro e gestão de usuários da barbearia ativa (/api/usuarios).
/// </summary>
[ApiController]
[Route("api/usuarios")]
[Authorize]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _usuarioService;

    public UsuariosController(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    [HttpGet]
    public async Task<IActionResult> ListarPaginadoAsync([FromQuery] FiltroPaginadoDto filtro)
    {
        var resultado = await _usuarioService.ListarPaginadoAsync(filtro);
        return Ok(resultado);
    }

    [HttpPost]
    public async Task<IActionResult> CriarAsync([FromBody] CriarUsuarioBarbeariaDto dto)
    {
        var criado = await _usuarioService.CriarAsync(dto);
        return Created($"/api/usuarios/{criado.UsuarioEmpresaId}", criado);
    }

    [HttpPut("{usuarioEmpresaId:long}")]
    public async Task<IActionResult> AtualizarAsync(long usuarioEmpresaId, [FromBody] AtualizarUsuarioBarbeariaDto dto)
    {
        var atualizado = await _usuarioService.AtualizarAsync(usuarioEmpresaId, dto);
        return Ok(atualizado);
    }
}
