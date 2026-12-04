namespace BarberERP.Api.Modulos.Autenticacao.Dtos;

/// <summary>
/// Representa um estabelecimento disponível para seleção durante o processo de login multiempresa.
/// </summary>
public class EmpresaDisponivelLoginDto
{
    public long EmpresaId { get; set; }
    public string NomeEmpresa { get; set; } = string.Empty;
    public string Papel { get; set; } = string.Empty;
    public List<string> Perfis { get; set; } = new();
}
