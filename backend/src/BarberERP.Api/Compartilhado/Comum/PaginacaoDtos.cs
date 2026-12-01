namespace BarberERP.Api.Compartilhado.Comum;

/// <summary>
/// Parâmetros padrão de busca paginada em toda a API.
/// </summary>
public class FiltroPaginadoDto
{
    public int Pagina { get; set; } = 1;
    public int TamanhoPagina { get; set; } = 20;
    public string? Busca { get; set; }
    public string? OrdenarPor { get; set; }
    public string Direcao { get; set; } = "asc";

    public void Normalizar()
    {
        if (Pagina < 1) Pagina = 1;
        if (TamanhoPagina < 1) TamanhoPagina = 20;
        if (TamanhoPagina > 100) TamanhoPagina = 100;
    }
}

/// <summary>
/// Envelope padrão de resposta paginada.
/// </summary>
public class ResultadoPaginadoDto<T>
{
    public List<T> Itens { get; set; } = new();
    public int Pagina { get; set; }
    public int TamanhoPagina { get; set; }
    public int TotalItens { get; set; }
    public int TotalPaginas => TamanhoPagina > 0 ? (int)Math.Ceiling((double)TotalItens / TamanhoPagina) : 0;
}
