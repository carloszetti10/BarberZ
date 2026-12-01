namespace BarberERP.Api.Modulos.Autenticacao.Dtos;

/// <summary>
/// Dados necessários para que o usuário autenticado altere sua própria senha.
/// Ao concluir a alteração, todas as outras sessões ativas serão encerradas.
/// </summary>
public class TrocarSenhaDto
{
    /// <summary>
    /// Senha atual do usuário para confirmação de identidade.
    /// </summary>
    public string SenhaAtual { get; set; } = string.Empty;

    /// <summary>
    /// Nova senha desejada (mínimo de 8 caracteres contendo letras e números).
    /// </summary>
    public string NovaSenha { get; set; } = string.Empty;

    /// <summary>
    /// Confirmação da nova senha (deve ser idêntica a NovaSenha).
    /// </summary>
    public string ConfirmacaoNovaSenha { get; set; } = string.Empty;
}
