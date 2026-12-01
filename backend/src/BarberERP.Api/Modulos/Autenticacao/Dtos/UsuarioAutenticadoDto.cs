namespace BarberERP.Api.Modulos.Autenticacao.Dtos;

/// <summary>
/// Dados do usuário autenticado retornados pelo endpoint /api/autenticacao/eu e após o login.
/// </summary>
public class UsuarioAutenticadoDto
{
    /// <summary>
    /// Identificador do usuário logado.
    /// </summary>
    public long UsuarioId { get; set; }

    /// <summary>
    /// Nome de exibição do usuário.
    /// </summary>
    public string NomeUsuario { get; set; } = string.Empty;

    /// <summary>
    /// E-mail de login do usuário.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Identificador da barbearia ativa na sessão atual (nulo para AdmSistema).
    /// </summary>
    public long? EmpresaId { get; set; }

    /// <summary>
    /// Nome da barbearia ativa na sessão atual.
    /// </summary>
    public string NomeEmpresa { get; set; } = string.Empty;

    /// <summary>
    /// Papel do usuário na barbearia ativa (ex.: "Proprietario", "Barbeiro").
    /// </summary>
    public string Papel { get; set; } = string.Empty;
}
