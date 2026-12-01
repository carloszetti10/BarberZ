namespace BarberERP.Api.Modulos.Autenticacao.Models;

/// <summary>
/// Trilha de eventos relevantes de segurança (login, logout, revogação de sessão e troca de senha).
/// Tabela somente de inserção para rastreabilidade de acesso.
/// </summary>
public class EventoSeguranca
{
    /// <summary>
    /// Identificador único do evento de segurança.
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// Identificador do usuário associado ao evento (pode ser nulo se o usuário não foi identificado).
    /// </summary>
    public long? UsuarioId { get; set; }

    /// <summary>
    /// Identificador da barbearia ativa no momento do evento (quando aplicável).
    /// </summary>
    public long? EmpresaId { get; set; }

    /// <summary>
    /// Tipo do evento ocorrido (ex.: "LoginSucesso", "Logout", "SessaoRevogada", "SenhaTrocada").
    /// </summary>
    public string TipoEvento { get; set; } = string.Empty;

    /// <summary>
    /// Resumo legível do evento sem conter senhas, tokens ou dados sensíveis.
    /// </summary>
    public string? Detalhes { get; set; }

    /// <summary>
    /// Endereço IP de origem da ação.
    /// </summary>
    public string? EnderecoIp { get; set; }

    /// <summary>
    /// Data e hora em UTC em que o evento foi registrado.
    /// </summary>
    public DateTime CriadoEm { get; set; }
}
