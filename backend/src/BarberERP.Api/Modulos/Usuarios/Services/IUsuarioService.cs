using BarberERP.Api.Compartilhado.Comum;
using BarberERP.Api.Modulos.Usuarios.Dtos;

namespace BarberERP.Api.Modulos.Usuarios.Services;

/// <summary>
/// Contrato do serviço de cadastro e gestão de usuários dentro do estabelecimento ativo.
/// </summary>
public interface IUsuarioService
{
    Task<ResultadoPaginadoDto<UsuarioBarbeariaDto>> ListarPaginadoAsync(FiltroPaginadoDto filtro);
    Task<UsuarioBarbeariaDto> CriarAsync(CriarUsuarioBarbeariaDto dto);
    Task<UsuarioBarbeariaDto> AtualizarAsync(long usuarioEmpresaId, AtualizarUsuarioBarbeariaDto dto);
    Task<UsuarioBarbeariaDto> DefinirPerfisAsync(long usuarioEmpresaId, DefinirPerfisUsuarioDto dto);
}
