namespace BarberERP.Api.Modulos.Usuarios.Models;

/// <summary>
/// Login global do usuário (e-mail único e senha com hash).
/// Um usuário pode trabalhar em uma ou mais barbearias por meio de UsuarioEmpresa.
/// </summary>
public class Usuario
{
    public long Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string HashSenha { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
