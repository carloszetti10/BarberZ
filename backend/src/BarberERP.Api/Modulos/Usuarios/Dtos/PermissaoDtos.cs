namespace BarberERP.Api.Modulos.Usuarios.Dtos;

public class PermissaoSistemaDto
{
    public long Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Modulo { get; set; } = string.Empty;
}

public class GrupoPermissaoDto
{
    public long Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public List<long> PermissaoIds { get; set; } = new();
}

public class AtualizarPermissoesGrupoDto
{
    public List<long> PermissaoIds { get; set; } = new();
}

public class PermissaoEfetivaUsuarioDto
{
    public long PermissaoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Modulo { get; set; } = string.Empty;
    public bool PermitidoNoGrupo { get; set; }
    public bool? ExcecaoIndividual { get; set; }
    public bool PermitidoEfetivo => ExcecaoIndividual ?? PermitidoNoGrupo;
}

public class SalvarExcecoesUsuarioDto
{
    public List<ItemExcecaoPermissaoDto> Excecoes { get; set; } = new();
}

public class ItemExcecaoPermissaoDto
{
    public long PermissaoId { get; set; }
    public bool? Permitido { get; set; }
}
