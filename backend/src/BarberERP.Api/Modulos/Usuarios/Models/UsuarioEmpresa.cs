using BarberERP.Api.Modulos.Empresas.Models;

namespace BarberERP.Api.Modulos.Usuarios.Models;

/// <summary>
/// Vínculo entre um usuário e uma barbearia, definindo o papel exercido nela.
/// </summary>
public class UsuarioEmpresa
{
    public long Id { get; set; }
    public long UsuarioId { get; set; }
    public long EmpresaId { get; set; }
    public long? GrupoId { get; set; }
    public string Papel { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public Usuario Usuario { get; set; } = null!;
    public Empresa Empresa { get; set; } = null!;
    public GrupoPermissao? Grupo { get; set; }
}
