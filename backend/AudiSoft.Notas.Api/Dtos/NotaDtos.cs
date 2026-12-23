using System.ComponentModel.DataAnnotations;
using AudiSoft.Notas.Api.Validaciones;

namespace AudiSoft.Notas.Api.Dtos;

public class GuardarNotaDto
{
    [Required(ErrorMessage = "El nombre de la nota es obligatorio.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
    public string Nombre { get; init => field = value?.Trim() ?? ""; } = "";

    [Required(ErrorMessage = "Selecciona un profesor.")]
    public int? IdProfesor { get; init; }

    [Required(ErrorMessage = "Selecciona un estudiante.")]
    public int? IdEstudiante { get; init; }

    [Required(ErrorMessage = "El valor es obligatorio.")]
    [ValorNota]
    public decimal? Valor { get; init; }
}

public record NotaDto(
    int Id,
    string Nombre,
    int IdProfesor,
    string NombreProfesor,
    int IdEstudiante,
    string NombreEstudiante,
    decimal Valor);
