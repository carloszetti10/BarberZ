namespace BarberERP.Api.Modulos.Usuarios.Dtos;

/// <summary>
/// Dados para cadastrar um usuário dentro do estabelecimento ativo, vinculando-o a um ou mais perfis.
/// </summary>
public class CriarUsuarioBarbeariaDto
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public string SenhaProvisoria { get; set; } = string.Empty;
    public List<long> PerfilIds { get; set; } = new();
}

/// <summary>
/// Dados para atualizar nome, telefone, perfis ou status de um usuário do estabelecimento.
/// </summary>
public class AtualizarUsuarioBarbeariaDto
{
    public string Nome { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public List<long> PerfilIds { get; set; } = new();
    public bool Ativo { get; set; } = true;
}

/// <summary>
/// Dados para redefinir apenas os perfis de um vínculo usuário-empresa.
/// </summary>
public class DefinirPerfisUsuarioDto
{
    public List<long> PerfilIds { get; set; } = new();
}

public class UsuarioPerfilResumoDto
{
    public long PerfilId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Codigo { get; set; }
}

/// <summary>
/// Representação de um usuário vinculado ao estabelecimento para exibição nas listagens.
/// </summary>
public class UsuarioBarbeariaDto
{
    public long UsuarioEmpresaId { get; set; }
    public long UsuarioId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public List<UsuarioPerfilResumoDto> Perfis { get; set; } = new();
    public bool Ativo { get; set; }
    public bool ExigeTrocaSenha { get; set; }
    public DateTime CriadoEm { get; set; }
}
