using AudiSoft.Notas.Api.Dtos;
using AudiSoft.Notas.Api.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace AudiSoft.Notas.Api.Controllers;

[ApiController]
[Route("api/resumen")]
[Produces("application/json")]
public class ResumenController(ResumenService servicio) : ControllerBase
{
    /// <summary>Indicadores generales y mejores promedios para la página de inicio.</summary>
    [HttpGet]
    public Task<ResumenDto> Obtener(CancellationToken cancelacion) => servicio.ObtenerAsync(cancelacion);
}
