using BarberERP.Api.Compartilhado.Comum;
using BarberERP.Api.Modulos.Usuarios.Dtos;

namespace BarberERP.Api.Modulos.Usuarios.Services;

public interface IPerfilService
{
    Task<ResultadoPaginadoDto<PerfilDto>> ListarPaginadoAsync(FiltroPerfilDto filtro);
    Task<PerfilDto> ObterPorIdAsync(long perfilId);
    Task<PerfilDto> CriarAsync(CriarPerfilDto dto);
    Task<PerfilDto> AtualizarAsync(long perfilId, AtualizarPerfilDto dto);
    Task ExcluirAsync(long perfilId);
    Task DefinirPermissoesAsync(long perfilId, DefinirPermissoesPerfilDto dto);
}
