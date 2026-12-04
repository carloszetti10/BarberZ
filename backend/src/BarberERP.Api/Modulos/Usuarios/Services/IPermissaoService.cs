using BarberERP.Api.Modulos.Usuarios.Dtos;

namespace BarberERP.Api.Modulos.Usuarios.Services;

/// <summary>
/// Contrato do serviço de permissões, catálogo e exceções individuais por vínculo.
/// </summary>
public interface IPermissaoService
{
    Task GarantirCatalogoEPerfisPadraoAsync(long empresaId);
    Task<List<PermissaoSistemaDto>> ListarCatalogoAsync();
    Task<List<PermissaoEfetivaUsuarioDto>> ListarPermissoesDoUsuarioAsync(long usuarioEmpresaId);
    Task<List<string>> ListarCodigosPermissoesEfetivasAsync(long usuarioId, long empresaId);
    Task SalvarExcecoesDoUsuarioAsync(long usuarioEmpresaId, SalvarExcecoesUsuarioDto dto);
    Task<bool> UsuarioAtualTemPermissaoAsync(string codigoPermissao);
    Task ExigirPermissaoAsync(string codigoPermissao);
    void InvalidarCacheUsuario(long empresaId, long usuarioId);
    void InvalidarCacheEmpresa(long empresaId);
}
