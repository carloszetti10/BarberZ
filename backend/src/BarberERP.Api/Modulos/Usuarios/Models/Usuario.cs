namespace BarberERP.Api.Modulos.Usuarios.Models;

/// <summary>
/// Usuário das barbearias (Proprietário ou Barbeiro).
/// O Administrador Master do SaaS fica em outra tabela (administradores_sistema).
/// </summary>
public class Usuario
{
    public long Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public string HashSenha { get; set; } = string.Empty;
    public bool ExigeTrocaSenha { get; set; }
    public bool Ativo { get; set; } = true;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
