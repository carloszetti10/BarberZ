using BarberERP.Api.Compartilhado.Autorizacao;
using BarberERP.Api.Compartilhado.Comum;
using BarberERP.Api.Modulos.Usuarios.Dtos;
using BarberERP.Api.Modulos.Usuarios.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberERP.Api.Modulos.Usuarios.Controllers;

/// <summary>
/// Endpoints de cadastro e gestão de usuários do estabelecimento ativo (/api/usuarios).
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
    [RequerPermissao(CatalogoPermissoes.UsuariosVisualizar)]
    public async Task<IActionResult> ListarPaginadoAsync([FromQuery] FiltroPaginadoDto filtro)
    {
        var resultado = await _usuarioService.ListarPaginadoAsync(filtro);
        return Ok(resultado);
    }

    [HttpPost]
    [RequerPermissao(CatalogoPermissoes.UsuariosCriar)]
    public async Task<IActionResult> CriarAsync([FromBody] CriarUsuarioBarbeariaDto dto)
    {
        var criado = await _usuarioService.CriarAsync(dto);
        return Created($"/api/usuarios/{criado.UsuarioEmpresaId}", criado);
    }

    [HttpPut("{usuarioEmpresaId:long}")]
    [RequerPermissao(CatalogoPermissoes.UsuariosEditar)]
    public async Task<IActionResult> AtualizarAsync(long usuarioEmpresaId, [FromBody] AtualizarUsuarioBarbeariaDto dto)
    {
        var atualizado = await _usuarioService.AtualizarAsync(usuarioEmpresaId, dto);
        return Ok(atualizado);
    }

    [HttpPut("{usuarioEmpresaId:long}/perfis")]
    [RequerPermissao(CatalogoPermissoes.UsuariosEditar)]
    public async Task<IActionResult> DefinirPerfisAsync(long usuarioEmpresaId, [FromBody] DefinirPerfisUsuarioDto dto)
    {
        var atualizado = await _usuarioService.DefinirPerfisAsync(usuarioEmpresaId, dto);
        return Ok(atualizado);
    }
}
