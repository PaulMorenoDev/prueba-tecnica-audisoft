using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AudiSoft.Notas.Api.Errores;

/// <summary>Convierte las excepciones en respuestas ProblemDetails con un mensaje para el usuario.</summary>
public class ManejadorExcepciones(
    IProblemDetailsService problemas,
    ILogger<ManejadorExcepciones> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext contexto, Exception excepcion, CancellationToken cancelacion)
    {
        var (estado, titulo, detalle) = excepcion switch
        {
            NoEncontradoException => (404, "Recurso no encontrado", excepcion.Message),
            ReglaNegocioException => (400, "Datos no válidos", excepcion.Message),
            ConflictoException => (409, "Operación no permitida", excepcion.Message),
            // Otro usuario cambió o eliminó datos relacionados al mismo tiempo.
            DbUpdateException => (409, "Operación no permitida",
                "No se pudo guardar el cambio porque los datos relacionados cambiaron. Actualiza la página e intenta de nuevo."),
            _ => (500, "Error interno", "Ocurrió un error inesperado. Intenta de nuevo más tarde.")
        };

        if (estado == 500 || excepcion is DbUpdateException)
        {
            logger.LogError(excepcion, "Error al procesar {Metodo} {Ruta}",
                contexto.Request.Method, contexto.Request.Path);
        }

        contexto.Response.StatusCode = estado;
        return await problemas.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = contexto,
            ProblemDetails = new ProblemDetails { Status = estado, Title = titulo, Detail = detalle }
        });
    }
}
