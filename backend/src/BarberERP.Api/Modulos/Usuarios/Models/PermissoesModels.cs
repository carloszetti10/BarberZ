using BarberERP.Api.Compartilhado.Persistencia;

namespace BarberERP.Api.Modulos.Usuarios.Models;

/// <summary>
/// Grupo de permissões pertencente a uma barbearia (ex.: "Proprietario", "Barbeiro").
/// </summary>
public class GrupoPermissao : IEntidadeDaEmpresa
{
    public long Id { get; set; }
    public long EmpresaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Catálogo global de permissões do sistema (ex.: "agenda.criar", "clientes.cadastrar").
/// </summary>
public class Permissao
{
    public long Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Modulo { get; set; } = string.Empty;
}

/// <summary>
/// Relacionamento entre um grupo de permissões e as permissões padrão atribuídas a ele.
/// </summary>
public class GrupoPermissaoItem
{
    public long GrupoId { get; set; }
    public long PermissaoId { get; set; }

    public GrupoPermissao Grupo { get; set; } = null!;
    public Permissao Permissao { get; set; } = null!;
}

/// <summary>
/// Exceção individual de permissão para um usuário específico na barbearia.
/// Permitido = true libera além do grupo; Permitido = false bloqueia mesmo que o grupo permita.
/// </summary>
public class UsuarioPermissao
{
    public long Id { get; set; }
    public long UsuarioEmpresaId { get; set; }
    public long PermissaoId { get; set; }
    public bool Permitido { get; set; }

    public UsuarioEmpresa UsuarioEmpresa { get; set; } = null!;
    public Permissao Permissao { get; set; } = null!;
}
