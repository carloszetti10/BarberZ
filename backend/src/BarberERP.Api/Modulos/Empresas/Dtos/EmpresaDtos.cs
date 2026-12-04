namespace BarberERP.Api.Modulos.Empresas.Dtos;

public class EmpresaMasterDto
{
    public long Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string FusoHorario { get; set; } = "America/Sao_Paulo";
    public bool Ativa { get; set; }
    public string? CorPrimaria { get; set; }
    public long? PlanoId { get; set; }
    public DateTime? DataVencimento { get; set; }
    public DateTime CriadoEm { get; set; }
    public string? ResponsavelNome { get; set; }
    public string? ResponsavelEmail { get; set; }
    public int TotalUsuarios { get; set; }
}

public class SalvarEmpresaMasterDto
{
    public string Nome { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string FusoHorario { get; set; } = "America/Sao_Paulo";
    public bool Ativa { get; set; } = true;
    public string? CorPrimaria { get; set; }
    public long? PlanoId { get; set; }
    public DateTime? DataVencimento { get; set; }

    // Dados opcionais do primeiro proprietário ao criar uma nova empresa
    public string? ResponsavelNome { get; set; }
    public string? ResponsavelEmail { get; set; }
    public string? ResponsavelTelefone { get; set; }
    public string? SenhaProvisoria { get; set; }
}

public class UsuarioMasterDto
{
    public long UsuarioEmpresaId { get; set; }
    public long UsuarioId { get; set; }
    public long EmpresaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public string Empresa { get; set; } = string.Empty;
    public string Perfil { get; set; } = string.Empty;
    public bool Ativo { get; set; }
}

public class CriarUsuarioMasterDto
{
    public long EmpresaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public string SenhaProvisoria { get; set; } = string.Empty;
    public string CodigoPerfil { get; set; } = "PROPRIETARIO";
    public bool Ativo { get; set; } = true;
}

public class PainelAdminDto
{
    public IReadOnlyList<EmpresaMasterDto> Empresas { get; set; } = [];
    public IReadOnlyList<UsuarioMasterDto> Usuarios { get; set; } = [];
    public int TotalEmpresas { get; set; }
    public int EmpresasAtivas { get; set; }
    public int TotalUsuarios { get; set; }
}
