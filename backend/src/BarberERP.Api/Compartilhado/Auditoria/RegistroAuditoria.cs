using BarberERP.Api.Compartilhado.Persistencia;

namespace BarberERP.Api.Compartilhado.Auditoria;

/// <summary>
/// Representa um registro imutável (somente inserção) na tabela "auditoria".
/// Armazena quem mudou o quê, quando e com qual CorrelationId.
/// </summary>
public class RegistroAuditoria : IEntidadeDaEmpresa
{
    /// <summary>
    /// Identificador único do registro de auditoria.
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// Identificador da barbearia (empresa) à qual o registro pertence.
    /// </summary>
    public long EmpresaId { get; set; }

    /// <summary>
    /// Identificador do usuário que executou a ação (nulo apenas em processos internos sem usuário).
    /// </summary>
    public long? UsuarioId { get; set; }

    /// <summary>
    /// Nome da entidade auditada (ex.: "Agendamento", "Servico", "Parametro").
    /// </summary>
    public string Entidade { get; set; } = string.Empty;

    /// <summary>
    /// Identificador (chave primária) do registro alterado na entidade de origem.
    /// </summary>
    public string EntidadeId { get; set; } = string.Empty;

    /// <summary>
    /// Tipo da operação realizada: "Inclusao", "Alteracao" ou "Exclusao".
    /// </summary>
    public string Acao { get; set; } = string.Empty;

    /// <summary>
    /// JSON com os valores anteriores à alteração (nulo em inclusões).
    /// Campos sensíveis são mascarados como "***".
    /// </summary>
    public string? ValoresAntes { get; set; }

    /// <summary>
    /// JSON com os novos valores após a alteração (nulo em exclusões).
    /// Campos sensíveis são mascarados como "***".
    /// </summary>
    public string? ValoresDepois { get; set; }

    /// <summary>
    /// Data e hora em UTC em que a alteração foi auditada.
    /// </summary>
    public DateTime CriadoEm { get; set; }

    /// <summary>
    /// Identificador de correlação da requisição para cruzar com os logs técnicos do Serilog.
    /// </summary>
    public string CorrelationId { get; set; } = string.Empty;
}
