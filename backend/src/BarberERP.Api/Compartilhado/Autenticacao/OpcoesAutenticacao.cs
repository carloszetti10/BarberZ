namespace BarberERP.Api.Compartilhado.Autenticacao;

/// <summary>
/// Configurações de tempo e segurança da autenticação por sessão.
/// Pode ser ajustado via appsettings.json na seção "Autenticacao".
/// </summary>
public class OpcoesAutenticacao
{
    public const string SecaoConfiguracao = "Autenticacao";

    /// <summary>
    /// Duração máxima absoluta da sessão em dias (padrão: 14 dias).
    /// </summary>
    public int SessaoDuracaoMaximaDias { get; set; } = 14;

    /// <summary>
    /// Dias sem uso até a sessão expirar por inatividade (padrão: 7 dias).
    /// </summary>
    public int SessaoInatividadeDias { get; set; } = 7;

    /// <summary>
    /// Quantidade máxima de falhas seguidas por e-mail antes do bloqueio temporário (padrão: 5).
    /// </summary>
    public int LimiteFalhasPorEmail { get; set; } = 5;

    /// <summary>
    /// Janela em minutos para contar falhas por e-mail (padrão: 15 minutos).
    /// </summary>
    public int JanelaFalhasEmailMinutos { get; set; } = 15;

    /// <summary>
    /// Limite de tentativas de login por minuto para o mesmo endereço IP (padrão: 10).
    /// </summary>
    public int LimiteTentativasPorIpPorMinuto { get; set; } = 10;
}
