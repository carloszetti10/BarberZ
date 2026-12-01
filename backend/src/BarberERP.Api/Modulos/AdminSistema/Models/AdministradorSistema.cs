namespace BarberERP.Api.Modulos.AdminSistema.Models;

/// <summary>
/// Administrador Master do SaaS Barber ERP.
/// Fica em tabela totalmente separada dos usuários das barbearias (usuarios / usuario_empresa).
/// </summary>
public class AdministradorSistema
{
    public long Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string HashSenha { get; set; } = string.Empty;
    public bool ExigeTrocaSenha { get; set; } = true;
    public bool Ativo { get; set; } = true;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
