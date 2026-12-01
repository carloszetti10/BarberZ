namespace BarberERP.Api.Modulos.Autenticacao.Dtos;

/// <summary>
/// Informações resumidas de uma sessão ativa exibidas na tela "Minha conta".
/// </summary>
public class SessaoAtivaDto
{
    /// <summary>
    /// Identificador da sessão (usado para permitir o encerramento remoto).
    /// </summary>
    public long SessaoId { get; set; }

    /// <summary>
    /// Endereço IP associado à sessão.
    /// </summary>
    public string? EnderecoIp { get; set; }

    /// <summary>
    /// Navegador ou dispositivo que originou a sessão.
    /// </summary>
    public string? AgenteUsuario { get; set; }

    /// <summary>
    /// Data e hora em UTC em que a sessão foi iniciada.
    /// </summary>
    public DateTime CriadoEm { get; set; }

    /// <summary>
    /// Data e hora em UTC da última atividade registrada nessa sessão.
    /// </summary>
    public DateTime UltimoAcessoEm { get; set; }

    /// <summary>
    /// Data e hora em UTC em que a sessão expirará definitivamente.
    /// </summary>
    public DateTime ExpiraEm { get; set; }

    /// <summary>
    /// Indica se esta é a sessão que está realizando a consulta atual.
    /// </summary>
    public bool SessaoAtual { get; set; }
}
