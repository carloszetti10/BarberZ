using BarberERP.Api.Modulos.Usuarios.Dtos;

namespace BarberERP.Api.Modulos.Usuarios.Services;

/// <summary>
/// Contrato do serviço de grupos de permissões e exceções individuais da barbearia.
/// </summary>
public interface IPermissaoService
{
    Task<List<PermissaoSistemaDto>> ListarCatalogoAsync();
    Task<List<GrupoPermissaoDto>> ListarGruposDaEmpresaAsync();
    Task AtualizarPermissoesDoGrupoAsync(long grupoId, AtualizarPermissoesGrupoDto dto);
    Task<List<PermissaoEfetivaUsuarioDto>> ListarPermissoesDoUsuarioAsync(long usuarioEmpresaId);
    Task SalvarExcecoesDoUsuarioAsync(long usuarioEmpresaId, SalvarExcecoesUsuarioDto dto);
    Task<bool> UsuarioAtualTemPermissaoAsync(string codigoPermissao);
    Task ExigirPermissaoAsync(string codigoPermissao);
}
