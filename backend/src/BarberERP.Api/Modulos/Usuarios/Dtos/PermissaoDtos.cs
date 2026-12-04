using BarberERP.Api.Compartilhado.Comum;

namespace BarberERP.Api.Modulos.Usuarios.Dtos;

public class PermissaoSistemaDto
{
    public long Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Modulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
}

public class PerfilDto
{
    public long Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string? Codigo { get; set; }
    public bool Sistema { get; set; }
    public bool Ativo { get; set; }
    public int QuantidadeUsuarios { get; set; }
    public List<string> CodigosPermissoes { get; set; } = new();
}

public class CriarPerfilDto
{
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
}

public class AtualizarPerfilDto
{
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public bool Ativo { get; set; } = true;
}

public class FiltroPerfilDto : FiltroPaginadoDto
{
    public bool? Ativo { get; set; }
}

public class DefinirPermissoesPerfilDto
{
    public List<string> CodigosPermissoes { get; set; } = new();
}

public class PermissaoEfetivaUsuarioDto
{
    public long PermissaoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Modulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public bool Concedida { get; set; }
    public string Origem { get; set; } = "Negada";
    public List<string> Perfis { get; set; } = new();
    public bool? ExcecaoIndividual { get; set; }
    public string? Motivo { get; set; }
}

public class SalvarExcecoesUsuarioDto
{
    public List<ItemExcecaoPermissaoDto> Excecoes { get; set; } = new();
}

public class ItemExcecaoPermissaoDto
{
    public string CodigoPermissao { get; set; } = string.Empty;
    public bool? Concedida { get; set; }
    public string? Motivo { get; set; }
}
