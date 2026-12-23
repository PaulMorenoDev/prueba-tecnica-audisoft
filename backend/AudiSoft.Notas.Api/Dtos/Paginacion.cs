using System.ComponentModel.DataAnnotations;

namespace AudiSoft.Notas.Api.Dtos;

/// <summary>Parámetros comunes de los listados.</summary>
public class ConsultaPaginada
{
    [Range(1, 1_000_000, ErrorMessage = "La página debe estar entre 1 y 1.000.000.")]
    public int Pagina { get; init; } = 1;

    [Range(1, 100, ErrorMessage = "El tamaño de página debe estar entre 1 y 100.")]
    public int TamanoPagina { get; init; } = 10;

    /// <summary>Texto que se busca en los nombres.</summary>
    [StringLength(100, ErrorMessage = "La búsqueda puede tener máximo 100 caracteres.")]
    public string? Buscar { get; init; }

    /// <summary>Columna de orden. Si no se reconoce, se ordena por id.</summary>
    public string? OrdenarPor { get; init; }

    public bool Descendente { get; init; }
}

public class ConsultaNotas : ConsultaPaginada
{
    public int? IdEstudiante { get; init; }
    public int? IdProfesor { get; init; }
}

public record ResultadoPaginado<T>(IReadOnlyList<T> Elementos, int Pagina, int TamanoPagina, int Total)
{
    public int TotalPaginas => (int)Math.Ceiling(Total / (double)TamanoPagina);
}
