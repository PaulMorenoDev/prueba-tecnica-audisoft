using AudiSoft.Notas.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace AudiSoft.Notas.Api.Servicios;

public static class PaginacionExtensions
{
    /// <summary>Cuenta el total y trae solo la página solicitada desde la base de datos.</summary>
    public static async Task<ResultadoPaginado<T>> PaginarAsync<T>(
        this IQueryable<T> consulta, ConsultaPaginada parametros, CancellationToken cancelacion)
    {
        var total = await consulta.CountAsync(cancelacion);
        var elementos = await consulta
            .Skip((parametros.Pagina - 1) * parametros.TamanoPagina)
            .Take(parametros.TamanoPagina)
            .ToListAsync(cancelacion);

        return new ResultadoPaginado<T>(elementos, parametros.Pagina, parametros.TamanoPagina, total);
    }
}
