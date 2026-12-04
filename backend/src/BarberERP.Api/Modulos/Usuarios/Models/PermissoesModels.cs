using BarberERP.Api.Compartilhado.Auditoria;
using BarberERP.Api.Compartilhado.Persistencia;

namespace BarberERP.Api.Modulos.Usuarios.Models;

/// <summary>
/// Perfil de permissões pertencente a um estabelecimento (ex.: "Proprietário", "Colaborador", ou perfis customizados).
/// </summary>
public class Perfil : IEntidadeDaEmpresa, IAuditavel
{
    public long Id { get; set; }
    public long EmpresaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string? Codigo { get; set; }
    public bool Sistema { get; set; }
    public bool Ativo { get; set; } = true;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime? AtualizadoEm { get; set; }

    public ICollection<PerfilPermissao> Permissoes { get; set; } = new List<PerfilPermissao>();
    public ICollection<UsuarioPerfil> Usuarios { get; set; } = new List<UsuarioPerfil>();
}

/// <summary>
/// Catálogo global de permissões do sistema (ex.: "clientes.visualizar", "agenda.agendamentos.criar").
/// </summary>
public class Permissao
{
    public long Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Modulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;
}

/// <summary>
/// Relacionamento entre um perfil e as permissões concedidas por ele.
/// </summary>
public class PerfilPermissao : IEntidadeDaEmpresa, IAuditavel
{
    public long EmpresaId { get; set; }
    public long PerfilId { get; set; }
    public long PermissaoId { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public Perfil Perfil { get; set; } = null!;
    public Permissao Permissao { get; set; } = null!;
}

/// <summary>
/// Vínculo N:N entre um usuário da empresa e seus perfis ativos naquele estabelecimento.
/// </summary>
public class UsuarioPerfil : IEntidadeDaEmpresa, IAuditavel
{
    public long EmpresaId { get; set; }
    public long UsuarioEmpresaId { get; set; }
    public long PerfilId { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public UsuarioEmpresa UsuarioEmpresa { get; set; } = null!;
    public Perfil Perfil { get; set; } = null!;
}

/// <summary>
/// Exceção individual de permissão para um usuário específico no estabelecimento.
/// Concedida = true libera além dos perfis; Concedida = false nega mesmo que algum perfil conceda.
/// </summary>
public class UsuarioPermissao : IEntidadeDaEmpresa, IAuditavel
{
    public long Id { get; set; }
    public long EmpresaId { get; set; }
    public long UsuarioEmpresaId { get; set; }
    public long PermissaoId { get; set; }
    public bool Concedida { get; set; }
    public string? Motivo { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime? AtualizadoEm { get; set; }

    public UsuarioEmpresa UsuarioEmpresa { get; set; } = null!;
    public Permissao Permissao { get; set; } = null!;
}
