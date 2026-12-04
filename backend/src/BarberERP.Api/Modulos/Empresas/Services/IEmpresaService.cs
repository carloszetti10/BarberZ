using BarberERP.Api.Modulos.Empresas.Dtos;

namespace BarberERP.Api.Modulos.Empresas.Services;

public interface IEmpresaService
{
    Task<PainelAdminDto> ObterPainelAsync();
    Task<EmpresaMasterDto> CriarEmpresaAsync(SalvarEmpresaMasterDto dto);
    Task<EmpresaMasterDto> AtualizarEmpresaAsync(long id, SalvarEmpresaMasterDto dto);
    Task ExcluirEmpresaAsync(long id);
    Task<UsuarioMasterDto> CriarUsuarioMasterAsync(CriarUsuarioMasterDto dto);
}
