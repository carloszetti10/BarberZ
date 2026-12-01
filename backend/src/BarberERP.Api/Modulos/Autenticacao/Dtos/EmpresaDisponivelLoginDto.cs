namespace BarberERP.Api.Modulos.Autenticacao.Dtos;

/// <summary>
/// Representa uma barbearia disponível para seleção durante o processo de login multiempresa.
/// </summary>
public class EmpresaDisponivelLoginDto
{
    /// <summary>
    /// Identificador da barbearia (empresa).
    /// </summary>
    public long EmpresaId { get; set; }

    /// <summary>
    /// Nome de exibição da barbearia.
    /// </summary>
    public string NomeEmpresa { get; set; } = string.Empty;

    /// <summary>
    /// Papel do usuário nesta barbearia (ex.: "Proprietario", "Barbeiro").
    /// </summary>
    public string Papel { get; set; } = string.Empty;
}
