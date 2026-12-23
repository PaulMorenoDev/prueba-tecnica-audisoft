using System.Linq.Expressions;
using AudiSoft.Notas.Api.Data;
using AudiSoft.Notas.Api.Dtos;
using AudiSoft.Notas.Api.Errores;
using AudiSoft.Notas.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AudiSoft.Notas.Api.Servicios;

public class NotasService(NotasDbContext contexto)
{
    private static readonly Expression<Func<Nota, NotaDto>> ADto = n => new NotaDto(
        n.Id, n.Nombre,
        n.IdProfesor, n.Profesor!.Nombre,
        n.IdEstudiante, n.Estudiante!.Nombre,
        n.Valor);

    public Task<ResultadoPaginado<NotaDto>> ListarAsync(ConsultaNotas parametros, CancellationToken cancelacion)
    {
        var consulta = contexto.Notas.AsNoTracking();

        if (parametros.IdEstudiante is { } idEstudiante)
        {
            consulta = consulta.Where(n => n.IdEstudiante == idEstudiante);
        }

        if (parametros.IdProfesor is { } idProfesor)
        {
            consulta = consulta.Where(n => n.IdProfesor == idProfesor);
        }

        if (!string.IsNullOrWhiteSpace(parametros.Buscar))
        {
            var texto = parametros.Buscar.Trim();
            consulta = consulta.Where(n =>
                n.Nombre.Contains(texto) ||
                n.Estudiante!.Nombre.Contains(texto) ||
                n.Profesor!.Nombre.Contains(texto));
        }

        var ordenada = (parametros.OrdenarPor?.ToLowerInvariant(), parametros.Descendente) switch
        {
            ("nombre", false) => consulta.OrderBy(n => n.Nombre).ThenBy(n => n.Id),
            ("nombre", true) => consulta.OrderByDescending(n => n.Nombre).ThenBy(n => n.Id),
            ("estudiante", false) => consulta.OrderBy(n => n.Estudiante!.Nombre).ThenBy(n => n.Id),
            ("estudiante", true) => consulta.OrderByDescending(n => n.Estudiante!.Nombre).ThenBy(n => n.Id),
            ("profesor", false) => consulta.OrderBy(n => n.Profesor!.Nombre).ThenBy(n => n.Id),
            ("profesor", true) => consulta.OrderByDescending(n => n.Profesor!.Nombre).ThenBy(n => n.Id),
            ("valor", false) => consulta.OrderBy(n => n.Valor).ThenBy(n => n.Id),
            ("valor", true) => consulta.OrderByDescending(n => n.Valor).ThenBy(n => n.Id),
            (_, true) => consulta.OrderByDescending(n => n.Id),
            _ => consulta.OrderBy(n => n.Id)
        };

        return ordenada.Select(ADto).PaginarAsync(parametros, cancelacion);
    }

    public async Task<NotaDto> ObtenerAsync(int id, CancellationToken cancelacion) =>
        await contexto.Notas.AsNoTracking().Where(n => n.Id == id).Select(ADto).SingleOrDefaultAsync(cancelacion)
        ?? throw NoEncontrada(id);

    public async Task<NotaDto> CrearAsync(GuardarNotaDto datos, CancellationToken cancelacion)
    {
        await ValidarRelacionesAsync(datos, cancelacion);

        var nota = new Nota
        {
            Nombre = datos.Nombre,
            IdProfesor = datos.IdProfesor!.Value,
            IdEstudiante = datos.IdEstudiante!.Value,
            Valor = datos.Valor!.Value
        };
        contexto.Notas.Add(nota);
        await contexto.SaveChangesAsync(cancelacion);
        return await ObtenerAsync(nota.Id, cancelacion);
    }

    public async Task<NotaDto> ActualizarAsync(int id, GuardarNotaDto datos, CancellationToken cancelacion)
    {
        var nota = await BuscarAsync(id, cancelacion);
        await ValidarRelacionesAsync(datos, cancelacion);

        nota.Nombre = datos.Nombre;
        nota.IdProfesor = datos.IdProfesor!.Value;
        nota.IdEstudiante = datos.IdEstudiante!.Value;
        nota.Valor = datos.Valor!.Value;
        await contexto.SaveChangesAsync(cancelacion);
        return await ObtenerAsync(id, cancelacion);
    }

    public async Task EliminarAsync(int id, CancellationToken cancelacion)
    {
        contexto.Notas.Remove(await BuscarAsync(id, cancelacion));
        await contexto.SaveChangesAsync(cancelacion);
    }

    // La llave foránea ya lo impide; esta comprobación permite dar un mensaje claro.
    private async Task ValidarRelacionesAsync(GuardarNotaDto datos, CancellationToken cancelacion)
    {
        if (!await contexto.Profesores.AnyAsync(p => p.Id == datos.IdProfesor, cancelacion))
        {
            throw new ReglaNegocioException("El profesor seleccionado no existe.");
        }

        if (!await contexto.Estudiantes.AnyAsync(e => e.Id == datos.IdEstudiante, cancelacion))
        {
            throw new ReglaNegocioException("El estudiante seleccionado no existe.");
        }
    }

    private async Task<Nota> BuscarAsync(int id, CancellationToken cancelacion) =>
        await contexto.Notas.FindAsync([id], cancelacion) ?? throw NoEncontrada(id);

    private static NoEncontradoException NoEncontrada(int id) => new($"No existe una nota con el id {id}.");
}
