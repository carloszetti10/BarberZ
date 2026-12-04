using BarberERP.Api.Modulos.Empresas.Dtos;
using BarberERP.Api.Modulos.Empresas.Models;

namespace BarberERP.Api.Modulos.Empresas.Repositories;

public interface IEmpresaRepository
{
    Task<IReadOnlyList<EmpresaMasterDto>> ListarEmpresasComResumoAsync();
    Task<IReadOnlyList<UsuarioMasterDto>> ListarUsuariosMasterAsync();
    Task<Empresa?> ObterPorIdAsync(long id);
    Task<bool> ExisteSlugAsync(string slug, long? ignorarEmpresaId = null);
    Task<int> ContarUsuariosVinculadosAsync(long empresaId);
    Task AdicionarAsync(Empresa empresa);
    Task AtualizarAsync(Empresa empresa);
    Task ExcluirAsync(Empresa empresa);
}
