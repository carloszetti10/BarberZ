namespace BarberERP.Web.Models;

public class RequisicaoLoginWeb
{
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
    public long? EmpresaId { get; set; }
    public bool ManterConectado { get; set; } = true;
}

public class RespostaLoginWeb
{
    public bool LoginConcluido { get; set; }
    public bool RequerSelecaoEmpresa { get; set; }
    public List<EmpresaDisponivelWeb> EmpresasDisponiveis { get; set; } = new();
    public UsuarioAutenticadoWeb? Usuario { get; set; }
}

public class EmpresaDisponivelWeb
{
    public long EmpresaId { get; set; }
    public string NomeEmpresa { get; set; } = string.Empty;
    public string Papel { get; set; } = string.Empty;
}

public class UsuarioAutenticadoWeb
{
    public long UsuarioId { get; set; }
    public string NomeUsuario { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public long? EmpresaId { get; set; }
    public string NomeEmpresa { get; set; } = string.Empty;
    public string Papel { get; set; } = string.Empty;
}
