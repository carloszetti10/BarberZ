using BarberERP.Api.Compartilhado.Auditoria;
using BarberERP.Api.Compartilhado.Persistencia;
using BarberERP.Api.Modulos.Empresas.Models;

namespace BarberERP.Api.Modulos.Usuarios.Models;

/// <summary>
/// Vínculo entre um usuário e um estabelecimento, com seus perfis em usuario_perfil.
/// </summary>
public class UsuarioEmpresa : IEntidadeDaEmpresa, IAuditavel
{
    public long Id { get; set; }
    public long UsuarioId { get; set; }
    public long EmpresaId { get; set; }
    public bool Ativo { get; set; } = true;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime? AtualizadoEm { get; set; }

    public Usuario Usuario { get; set; } = null!;
    public Empresa Empresa { get; set; } = null!;
    public ICollection<UsuarioPerfil> Perfis { get; set; } = new List<UsuarioPerfil>();
}
