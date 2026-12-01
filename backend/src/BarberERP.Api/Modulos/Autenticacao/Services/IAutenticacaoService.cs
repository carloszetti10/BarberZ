using BarberERP.Api.Modulos.Autenticacao.Dtos;

namespace BarberERP.Api.Modulos.Autenticacao.Services;

/// <summary>
/// Contrato do serviço de autenticação e gestão de sessões.
/// Concentra todas as regras de negócio de login, logout, troca de senha e controle de sessões.
/// </summary>
public interface IAutenticacaoService
{
    /// <summary>
    /// Valida credenciais, verifica limites de tentativas (por IP e e-mail) e inicia a sessão.
    /// Retorna a resposta para a API e, quando o login for concluído, o token bruto para gravação do cookie HttpOnly.
    /// </summary>
    Task<(RespostaLoginDto Resposta, string? TokenBrutoSessao)> EntrarAsync(
        RequisicaoLoginDto dadosLogin,
        string enderecoIp,
        string? agenteUsuario);

    /// <summary>
    /// Encerra a sessão atual do usuário logado e registra o evento de logout.
    /// </summary>
    Task SairAsync(string enderecoIp);

    /// <summary>
    /// Retorna os dados do usuário autenticado, incluindo empresa ativa e papel na sessão atual.
    /// </summary>
    Task<UsuarioAutenticadoDto> ObterUsuarioAtualAsync();

    /// <summary>
    /// Valida a senha atual, aplica a política da nova senha, atualiza o hash e revoga todas as outras sessões ativas.
    /// </summary>
    Task TrocarSenhaAsync(TrocarSenhaDto dadosTrocaSenha, string enderecoIp);

    /// <summary>
    /// Lista todas as sessões ativas do usuário logado para exibição na tela "Minha conta".
    /// </summary>
    Task<List<SessaoAtivaDto>> ListarSessoesAtivasAsync();

    /// <summary>
    /// Revoga uma sessão específica pertencente ao usuário logado.
    /// </summary>
    Task EncerrarSessaoAsync(long sessaoId, string enderecoIp);

    /// <summary>
    /// Encerra todas as sessões ativas do usuário logado.
    /// </summary>
    Task EncerrarTodasSessoesAsync(string enderecoIp);
}
