namespace BarberERP.Web.Models;

public class ResultadoPaginadoWeb<T>
{
    public List<T> Itens { get; set; } = new();
    public int Pagina { get; set; }
    public int TamanhoPagina { get; set; }
    public int TotalItens { get; set; }
    public int TotalPaginas { get; set; }
}

public class CriarUsuarioBarbeariaWeb
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public string SenhaProvisoria { get; set; } = string.Empty;
    public long GrupoId { get; set; }
}

public class AtualizarUsuarioBarbeariaWeb
{
    public string Nome { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public long GrupoId { get; set; }
    public bool Ativo { get; set; } = true;
}

public class UsuarioBarbeariaWeb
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
}

public class PermissaoSistemaWeb
{
    public long Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Modulo { get; set; } = string.Empty;
}

public class GrupoPermissaoWeb
{
    public long Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public List<long> PermissaoIds { get; set; } = new();
}

public class PermissaoEfetivaUsuarioWeb
{
    public long PermissaoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Modulo { get; set; } = string.Empty;
    public bool PermitidoNoGrupo { get; set; }
    public bool? ExcecaoIndividual { get; set; }
}
