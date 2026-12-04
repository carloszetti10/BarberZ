namespace BarberERP.Api.Modulos.Autenticacao.Dtos;

/// <summary>
/// Dados do usuário autenticado retornados pelo endpoint /api/autenticacao/eu e após o login.
/// </summary>
public class UsuarioAutenticadoDto
{
    public long UsuarioId { get; set; }
    public string NomeUsuario { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public long? EmpresaId { get; set; }
    public string NomeEmpresa { get; set; } = string.Empty;
    public string? CorPrimaria { get; set; }
    public string Papel { get; set; } = string.Empty;
    public bool EhAdmSistema { get; set; }
    public bool ExigeTrocaSenha { get; set; }
    public List<string> Perfis { get; set; } = new();
    public List<string> Permissoes { get; set; } = new();
}
