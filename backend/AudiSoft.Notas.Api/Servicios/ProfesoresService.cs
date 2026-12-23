using AudiSoft.Notas.Api.Data;
using AudiSoft.Notas.Api.Dtos;
using AudiSoft.Notas.Api.Errores;
using AudiSoft.Notas.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AudiSoft.Notas.Api.Servicios;

public class ProfesoresService(NotasDbContext contexto)
{
    public Task<ResultadoPaginado<ProfesorDto>> ListarAsync(ConsultaPaginada parametros, CancellationToken cancelacion)
    {
        var consulta = contexto.Profesores.AsNoTracking();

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
            (_, true) => consulta.OrderByDescending(x => x.Id),
            _ => consulta.OrderBy(x => x.Id)
        };

        return Proyectar(ordenada).PaginarAsync(parametros, cancelacion);
    }

    public Task<List<OpcionDto>> ListarOpcionesAsync(CancellationToken cancelacion) =>
        contexto.Profesores.AsNoTracking()
            .OrderBy(x => x.Nombre)
            .Select(x => new OpcionDto(x.Id, x.Nombre))
            .ToListAsync(cancelacion);

    public async Task<ProfesorDto> ObtenerAsync(int id, CancellationToken cancelacion) =>
        await Proyectar(contexto.Profesores.AsNoTracking().Where(x => x.Id == id)).SingleOrDefaultAsync(cancelacion)
        ?? throw NoEncontrado(id);

    public async Task<ProfesorDto> CrearAsync(GuardarPersonaDto datos, CancellationToken cancelacion)
    {
        var profesor = new Profesor { Nombre = datos.Nombre };
        contexto.Profesores.Add(profesor);
        await contexto.SaveChangesAsync(cancelacion);
        return await ObtenerAsync(profesor.Id, cancelacion);
    }

    public async Task<ProfesorDto> ActualizarAsync(int id, GuardarPersonaDto datos, CancellationToken cancelacion)
    {
        var profesor = await BuscarAsync(id, cancelacion);
        profesor.Nombre = datos.Nombre;
        await contexto.SaveChangesAsync(cancelacion);
        return await ObtenerAsync(id, cancelacion);
    }

    public async Task EliminarAsync(int id, CancellationToken cancelacion)
    {
        var profesor = await BuscarAsync(id, cancelacion);
        var notas = await contexto.Notas.CountAsync(n => n.IdProfesor == id, cancelacion);

        if (notas > 0)
        {
            var cantidad = notas == 1 ? "1 nota registrada" : $"{notas} notas registradas";
            throw new ConflictoException(
                $"No se puede eliminar a {profesor.Nombre} porque tiene {cantidad}. Elimina o reasigna primero sus notas.");
        }

        contexto.Profesores.Remove(profesor);
        await contexto.SaveChangesAsync(cancelacion);
    }

    private async Task<Profesor> BuscarAsync(int id, CancellationToken cancelacion) =>
        await contexto.Profesores.FindAsync([id], cancelacion) ?? throw NoEncontrado(id);

    private static NoEncontradoException NoEncontrado(int id) =>
        new($"No existe un profesor con el id {id}.");

    private static IQueryable<ProfesorDto> Proyectar(IQueryable<Profesor> consulta) =>
        consulta.Select(x => new ProfesorDto
        {
            Id = x.Id,
            Nombre = x.Nombre,
            CantidadNotas = x.Notas.Count
        });
}
