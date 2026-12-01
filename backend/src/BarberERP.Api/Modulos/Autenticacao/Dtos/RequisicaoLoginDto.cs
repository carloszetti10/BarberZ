namespace BarberERP.Api.Modulos.Autenticacao.Dtos;

/// <summary>
/// Dados enviados pelo usuário para realizar o login no sistema.
/// </summary>
public class RequisicaoLoginDto
{
    /// <summary>
    /// E-mail cadastrado do usuário.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Senha em texto plano enviada apenas na requisição de login (nunca armazenada ou registrada em log).
    /// </summary>
    public string Senha { get; set; } = string.Empty;

    /// <summary>
    /// Identificador da barbearia escolhida quando o usuário possui acesso a mais de uma empresa.
    /// Na primeira tentativa de login pode ser enviado nulo.
    /// </summary>
    public long? EmpresaId { get; set; }

    /// <summary>
    /// Quando verdadeiro, o cookie de sessão persiste por até 14 dias; caso contrário, expira ao fechar o navegador.
    /// </summary>
    public bool ManterConectado { get; set; } = true;
}
