namespace BarberERP.Api.Modulos.Autenticacao.Models;

/// <summary>
/// Registra cada tentativa de login (sucesso ou falha) para controle de bloqueio temporário
/// e limite de requisições por IP e por e-mail.
/// </summary>
public class TentativaLogin
{
    /// <summary>
    /// Identificador único da tentativa de login.
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// Hash SHA-256 do e-mail normalizado (minúsculo e sem espaços) para não expor e-mails no rastro.
    /// </summary>
    public string HashEmail { get; set; } = string.Empty;

    /// <summary>
    /// Endereço IP de origem da tentativa de autenticação.
    /// </summary>
    public string EnderecoIp { get; set; } = string.Empty;

    /// <summary>
    /// Indica se o login foi bem-sucedido (true) ou se falhou (false).
    /// </summary>
    public bool Sucesso { get; set; }

    /// <summary>
    /// Motivo interno da falha (ex.: "SenhaIncorreta", "UsuarioInativo", "BloqueadoTemporariamente").
    /// Nunca deve ser devolvido diretamente na resposta da API.
    /// </summary>
    public string? MotivoFalha { get; set; }

    /// <summary>
    /// Data e hora em UTC em que a tentativa ocorreu.
    /// </summary>
    public DateTime TentadoEm { get; set; }
}
