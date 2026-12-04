namespace BarberERP.Api.Modulos.Empresas.Models;

/// <summary>
/// Representa uma barbearia cadastrada na plataforma.
/// </summary>
public class Empresa
{
    public long Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string FusoHorario { get; set; } = "America/Sao_Paulo";
    public bool Ativa { get; set; } = true;
    public string? CorPrimaria { get; set; }
    public long? PlanoId { get; set; }
    public DateTime? DataVencimento { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
