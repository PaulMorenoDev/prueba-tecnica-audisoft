using System.ComponentModel.DataAnnotations;

namespace AudiSoft.Notas.Api.Dtos;

/// <summary>Datos para crear o actualizar un estudiante o un profesor.</summary>
public class GuardarPersonaDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
    public string Nombre { get; init => field = value?.Trim() ?? ""; } = "";
}

public record EstudianteDto
{
    public int Id { get; init; }
    public required string Nombre { get; init; }
    public int CantidadNotas { get; init; }

    /// <summary>Promedio con dos decimales, o null si aún no tiene notas.</summary>
    public decimal? Promedio
    {
        get;
        init => field = value is null ? null : Math.Round(value.Value, 2, MidpointRounding.AwayFromZero);
    }
}

public record ProfesorDto
{
    public int Id { get; init; }
    public required string Nombre { get; init; }
    public int CantidadNotas { get; init; }
}

/// <summary>Elemento para listas desplegables.</summary>
public record OpcionDto(int Id, string Nombre);
