using BarberERP.Api.Modulos.Autenticacao.Models;

namespace BarberERP.Api.Modulos.Autenticacao.Repositories;

/// <summary>
/// Contrato do repositório responsável pelo acesso aos dados de sessões no banco.
/// </summary>
public interface ISessaoRepository
{
    /// <summary>
    /// Busca uma sessão ativa ou histórica pelo hash SHA-256 do token.
    /// </summary>
    Task<Sessao?> ObterPorHashTokenAsync(string hashToken);

    /// <summary>
    /// Busca uma sessão específica pelo seu identificador.
    /// </summary>
    Task<Sessao?> ObterPorIdAsync(long sessaoId);

    /// <summary>
    /// Lista todas as sessões ativas (não revogadas e não expiradas) de um usuário.
    /// </summary>
    Task<List<Sessao>> ListarSessoesAtivasDoUsuarioAsync(long usuarioId, DateTime dataReferenciaUtc, bool ehAdmSistema = false);

    /// <summary>
    /// Adiciona uma nova sessão no banco de dados.
    /// </summary>
    Task AdicionarAsync(Sessao novaSessao);

    /// <summary>
    /// Atualiza a data de último acesso ou revogação de uma sessão existente.
    /// </summary>
    Task AtualizarAsync(Sessao sessao);

    /// <summary>
    /// Revoga todas as sessões ativas de um usuário, podendo manter a sessão atual se informado.
    /// </summary>
    Task RevogarSessoesDoUsuarioAsync(long usuarioId, DateTime dataRevogacaoUtc, long? sessaoIdParaManter = null, bool ehAdmSistema = false);
}
