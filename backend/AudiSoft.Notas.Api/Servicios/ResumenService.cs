using AudiSoft.Notas.Api.Data;
using AudiSoft.Notas.Api.Dtos;
using AudiSoft.Notas.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AudiSoft.Notas.Api.Servicios;

public class ResumenService(NotasDbContext contexto)
{
    private const int CantidadMejores = 5;

    public async Task<ResumenDto> ObtenerAsync(CancellationToken cancelacion)
    {
        var totalNotas = await contexto.Notas.CountAsync(cancelacion);
        var aprobadas = await contexto.Notas.CountAsync(n => n.Valor >= Nota.ValorAprobatorio, cancelacion);
        var promedio = await contexto.Notas.AverageAsync(n => (decimal?)n.Valor, cancelacion);

        var mejores = await contexto.Estudiantes.AsNoTracking()
            .Where(e => e.Notas.Any())
            .OrderByDescending(e => e.Notas.Average(n => n.Valor))
            .ThenBy(e => e.Nombre)
            .Take(CantidadMejores)
            .Select(e => new EstudianteDto
            {
                Id = e.Id,
                Nombre = e.Nombre,
                CantidadNotas = e.Notas.Count,
                Promedio = e.Notas.Average(n => (decimal?)n.Valor)
            })
            .ToListAsync(cancelacion);

        return new ResumenDto(
            await contexto.Estudiantes.CountAsync(cancelacion),
            await contexto.Profesores.CountAsync(cancelacion),
            totalNotas,
            promedio is null ? null : Math.Round(promedio.Value, 2, MidpointRounding.AwayFromZero),
            aprobadas,
            totalNotas - aprobadas,
            mejores);
    }
}
