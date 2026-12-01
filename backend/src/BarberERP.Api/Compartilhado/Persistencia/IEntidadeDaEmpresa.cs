namespace BarberERP.Api.Compartilhado.Persistencia;

/// <summary>
/// Marca entidades que pertencem a uma barbearia específica (empresa_id).
/// Todas elas recebem filtro global automático de leitura e bloqueio de gravação cruzada.
/// </summary>
public interface IEntidadeDaEmpresa
{
    long EmpresaId { get; set; }
}
