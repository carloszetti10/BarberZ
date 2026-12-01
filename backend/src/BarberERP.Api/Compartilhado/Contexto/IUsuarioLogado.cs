namespace BarberERP.Api.Compartilhado.Contexto;

/// <summary>
/// Única fonte oficial de identidade do usuário e da barbearia (empresa) na requisição atual.
/// Utilizada pelo AppDbContext (filtro global multiempresa), pela auditoria e pelos Services.
/// Nenhum controller deve receber EmpresaId por parâmetro do cliente.
/// </summary>
public interface IUsuarioLogado
{
    /// <summary>
    /// Indica se existe uma sessão válida autenticada na requisição atual.
    /// </summary>
    bool EstaAutenticado { get; }

    /// <summary>
    /// Identificador da sessão ativa (usado em logout, "Minha conta" e troca de senha).
    /// </summary>
    long? SessaoId { get; }

    /// <summary>
    /// Identificador do usuário autenticado.
    /// </summary>
    long UsuarioId { get; }

    /// <summary>
    /// Identificador da barbearia ativa fixada na sessão do usuário.
    /// </summary>
    long EmpresaId { get; }

    /// <summary>
    /// Papel do usuário dentro da barbearia ativa (ex.: "Proprietario", "Barbeiro").
    /// </summary>
    string Papel { get; }

    /// <summary>
    /// Identificador de correlação da requisição atual para rastreamento em logs e auditoria.
    /// </summary>
    string CorrelationId { get; }
}
