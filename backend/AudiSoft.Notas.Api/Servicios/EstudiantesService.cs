using AudiSoft.Notas.Api.Data;
using AudiSoft.Notas.Api.Dtos;
using AudiSoft.Notas.Api.Errores;
using AudiSoft.Notas.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AudiSoft.Notas.Api.Servicios;

public class EstudiantesService(NotasDbContext contexto)
{
    public Task<ResultadoPaginado<EstudianteDto>> ListarAsync(ConsultaPaginada parametros, CancellationToken cancelacion)
    {
        var consulta = contexto.Estudiantes.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(parametros.Buscar))
        {
            var texto = parametros.Buscar.Trim();
            consulta = consulta.Where(x => x.Nombre.Contains(texto));
        }

        var ordenada = (parametros.OrdenarPor?.ToLowerInvariant(), parametros.Descendente) switch
        {
            ("nombre", false) => consulta.OrderBy(x => x.Nombre).ThenBy(x => x.Id),
            ("nombre", true) => consulta.OrderByDescending(x => x.Nombre).ThenBy(x => x.Id),
            ("cantidadnotas", false) => consulta.OrderBy(x => x.Notas.Count).ThenBy(x => x.Id),
            ("cantidadnotas", true) => consulta.OrderByDescending(x => x.Notas.Count).ThenBy(x => x.Id),
            ("promedio", false) => consulta.OrderBy(x => x.Notas.Average(n => (decimal?)n.Valor)).ThenBy(x => x.Id),
            ("promedio", true) => consulta.OrderByDescending(x => x.Notas.Average(n => (decimal?)n.Valor)).ThenBy(x => x.Id),
            (_, true) => consulta.OrderByDescending(x => x.Id),
            _ => consulta.OrderBy(x => x.Id)
        };

        return Proyectar(ordenada).PaginarAsync(parametros, cancelacion);
    }

    public Task<List<OpcionDto>> ListarOpcionesAsync(CancellationToken cancelacion) =>
        contexto.Estudiantes.AsNoTracking()
            .OrderBy(x => x.Nombre)
            .Select(x => new OpcionDto(x.Id, x.Nombre))
            .ToListAsync(cancelacion);

    public async Task<EstudianteDto> ObtenerAsync(int id, CancellationToken cancelacion) =>
        await Proyectar(contexto.Estudiantes.AsNoTracking().Where(x => x.Id == id)).SingleOrDefaultAsync(cancelacion)
        ?? throw NoEncontrado(id);

    public async Task<EstudianteDto> CrearAsync(GuardarPersonaDto datos, CancellationToken cancelacion)
    {
        var estudiante = new Estudiante { Nombre = datos.Nombre };
        contexto.Estudiantes.Add(estudiante);
        await contexto.SaveChangesAsync(cancelacion);
        return await ObtenerAsync(estudiante.Id, cancelacion);
    }

    public async Task<EstudianteDto> ActualizarAsync(int id, GuardarPersonaDto datos, CancellationToken cancelacion)
    {
        var estudiante = await BuscarAsync(id, cancelacion);
        estudiante.Nombre = datos.Nombre;
        await contexto.SaveChangesAsync(cancelacion);
        return await ObtenerAsync(id, cancelacion);
    }

    public async Task EliminarAsync(int id, CancellationToken cancelacion)
    {
        var estudiante = await BuscarAsync(id, cancelacion);
        var notas = await contexto.Notas.CountAsync(n => n.IdEstudiante == id, cancelacion);

        if (notas > 0)
        {
            var cantidad = notas == 1 ? "1 nota registrada" : $"{notas} notas registradas";
            throw new ConflictoException(
                $"No se puede eliminar a {estudiante.Nombre} porque tiene {cantidad}. Elimina o reasigna primero sus notas.");
        }

        contexto.Estudiantes.Remove(estudiante);
        await contexto.SaveChangesAsync(cancelacion);
    }

    private async Task<Estudiante> BuscarAsync(int id, CancellationToken cancelacion) =>
        await contexto.Estudiantes.FindAsync([id], cancelacion) ?? throw NoEncontrado(id);

    private static NoEncontradoException NoEncontrado(int id) =>
        new($"No existe un estudiante con el id {id}.");

    private static IQueryable<EstudianteDto> Proyectar(IQueryable<Estudiante> consulta) =>
        consulta.Select(x => new EstudianteDto
        {
            Id = x.Id,
            Nombre = x.Nombre,
            CantidadNotas = x.Notas.Count,
            Promedio = x.Notas.Average(n => (decimal?)n.Valor)
        });
}
