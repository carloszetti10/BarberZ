namespace BarberERP.Api.Modulos.Autenticacao.Dtos;

/// <summary>
/// Resposta devolvida pelo endpoint de login.
/// Pode indicar que o login foi concluído ou que o usuário precisa escolher uma barbearia.
/// </summary>
public class RespostaLoginDto
{
    /// <summary>
    /// Verdadeiro quando a sessão foi criada e o cookie HttpOnly já foi gravado na resposta.
    /// </summary>
    public bool LoginConcluido { get; set; }

    /// <summary>
    /// Verdadeiro quando o usuário possui mais de uma barbearia ativa e precisa escolher em qual deseja entrar.
    /// </summary>
    public bool RequerSelecaoEmpresa { get; set; }

    /// <summary>
    /// Lista de barbearias disponíveis para escolha quando RequerSelecaoEmpresa for verdadeiro.
    /// </summary>
    public List<EmpresaDisponivelLoginDto> EmpresasDisponiveis { get; set; } = new();

    /// <summary>
    /// Dados básicos do usuário autenticado quando o login for concluído.
    /// </summary>
    public UsuarioAutenticadoDto? Usuario { get; set; }
}
