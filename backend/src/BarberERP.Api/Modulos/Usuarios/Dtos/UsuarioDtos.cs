namespace BarberERP.Api.Modulos.Usuarios.Dtos;

/// <summary>
/// Dados para cadastrar um usuário dentro da barbearia ativa, vinculando-o a um grupo de permissões.
/// </summary>
public class CriarUsuarioBarbeariaDto
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public string SenhaProvisoria { get; set; } = string.Empty;
    public long GrupoId { get; set; }
}

/// <summary>
/// Dados para atualizar nome, telefone, grupo ou status de um usuário da barbearia.
/// </summary>
public class AtualizarUsuarioBarbeariaDto
{
    public string Nome { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public long GrupoId { get; set; }
    public bool Ativo { get; set; } = true;
}

/// <summary>
/// Representação de um usuário vinculado à barbearia para exibição nas listagens.
/// </summary>
public class UsuarioBarbeariaDto
{
    public long UsuarioEmpresaId { get; set; }
    public long UsuarioId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public long? GrupoId { get; set; }
    public string NomeGrupo { get; set; } = string.Empty;
    public bool Ativo { get; set; }
    public bool ExigeTrocaSenha { get; set; }
    public DateTime CriadoEm { get; set; }
}
