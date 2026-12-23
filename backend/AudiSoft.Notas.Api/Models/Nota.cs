namespace AudiSoft.Notas.Api.Models;

public class Nota
{
    public const decimal ValorMinimo = 0.0m;
    public const decimal ValorMaximo = 5.0m;
    public const decimal ValorAprobatorio = 3.0m;

    public int Id { get; set; }

    /// <summary>Nombre de la evaluación, por ejemplo «Parcial 1 - Cálculo».</summary>
    public required string Nombre { get; set; }

    public int IdProfesor { get; set; }
    public Profesor? Profesor { get; set; }

    public int IdEstudiante { get; set; }
    public Estudiante? Estudiante { get; set; }

    public decimal Valor { get; set; }
}
