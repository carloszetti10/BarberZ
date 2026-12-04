namespace BarberERP.Api.Compartilhado.Autenticacao;

/// <summary>
/// Constantes centrais de autenticação, cookies, cabeçalhos de segurança e papéis do sistema.
/// Evita textos mágicos espalhados pelos módulos.
/// </summary>
public static class ConstantesAutenticacao
{
    /// <summary>
    /// Nome do cookie HttpOnly que armazena o token aleatório da sessão.
    /// </summary>
    public const string NomeCookieSessao = "barber_sessao";

    /// <summary>
    /// Nome do cabeçalho exigido como proteção extra contra CSRF em requisições de escrita na API.
    /// </summary>
    public const string CabecalhoProtecaoCsrf = "X-Requested-With";

    /// <summary>
    /// Valor esperado no cabeçalho de proteção contra CSRF.
    /// </summary>
    public const string ValorCabecalhoProtecaoCsrf = "BarberERP";

    /// <summary>
    /// Nome do cabeçalho usado para rastrear uma requisição ponta a ponta (logs e auditoria).
    /// </summary>
    public const string CabecalhoCorrelationId = "X-Correlation-Id";

    /// <summary>
    /// Nomes das claims preenchidas no ClaimsPrincipal após a validação da sessão.
    /// </summary>
    public static class Claims
    {
        public const string UsuarioId = "barber:usuario_id";
        public const string EmpresaId = "barber:empresa_id";
        public const string SessaoId = "barber:sessao_id";
        public const string Papel = "barber:papel";
    }

    /// <summary>
    /// Papéis oficiais do sistema.
    /// </summary>
    public static class Papeis
    {
        public const string AdmSistema = "AdmSistema";
        public const string Proprietario = "Proprietario";
        public const string Colaborador = "Colaborador";
    }

    /// <summary>
    /// Códigos fixos dos perfis padrão criados automaticamente para cada estabelecimento.
    /// </summary>
    public static class CodigosPerfil
    {
        public const string Proprietario = "PROPRIETARIO";
        public const string Colaborador = "COLABORADOR";
    }
}
