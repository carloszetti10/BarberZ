using BarberERP.Api.Modulos.Usuarios.Models;

namespace BarberERP.Api.Modulos.Usuarios.Repositories;

/// <summary>
/// Repositório de grupos de permissões, catálogo de permissões e exceções individuais.
/// </summary>
public interface IPermissaoRepository
{
    Task<List<Permissao>> ListarTodasPermissoesAsync();
    Task GarantirCatalogoPermissoesAsync(List<Permissao> permissoesPadrao);
    Task<List<GrupoPermissao>> ListarGruposDaEmpresaAsync(long empresaId);
    Task<GrupoPermissao?> ObterGrupoPorIdAsync(long grupoId, long empresaId);
    Task<GrupoPermissao> AdicionarGrupoAsync(GrupoPermissao grupo);
    Task<List<long>> ListarPermissaoIdsDoGrupoAsync(long grupoId);
    Task AtualizarPermissoesDoGrupoAsync(long grupoId, List<long> permissaoIds);
    Task<List<UsuarioPermissao>> ListarExcecoesDoUsuarioAsync(long usuarioEmpresaId);
    Task SalvarExcecoesDoUsuarioAsync(long usuarioEmpresaId, List<(long PermissaoId, bool Permitido)> excecoes);
}
