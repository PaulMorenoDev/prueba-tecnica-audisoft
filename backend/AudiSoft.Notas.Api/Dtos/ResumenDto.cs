namespace AudiSoft.Notas.Api.Dtos;

public record ResumenDto(
    int TotalEstudiantes,
    int TotalProfesores,
    int TotalNotas,
    decimal? PromedioGeneral,
    int NotasAprobadas,
    int NotasReprobadas,
    IReadOnlyList<EstudianteDto> MejoresEstudiantes);
