using AudiSoft.Notas.Api.Dtos;
using AudiSoft.Notas.Api.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace AudiSoft.Notas.Api.Controllers;

[ApiController]
[Route("api/notas")]
[Produces("application/json")]
public class NotasController(NotasService servicio) : ControllerBase
{
    /// <summary>Lista paginada, con búsqueda, orden y filtros por estudiante y profesor.</summary>
    [HttpGet]
    public Task<ResultadoPaginado<NotaDto>> Listar([FromQuery] ConsultaNotas parametros, CancellationToken cancelacion) =>
        servicio.ListarAsync(parametros, cancelacion);

    /// <summary>Consulta una nota por su id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<NotaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<NotaDto> Obtener(int id, CancellationToken cancelacion) =>
        servicio.ObtenerAsync(id, cancelacion);

    /// <summary>Crea una nota.</summary>
    [HttpPost]
    [ProducesResponseType<NotaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<NotaDto>> Crear(GuardarNotaDto datos, CancellationToken cancelacion)
    {
        var creada = await servicio.CrearAsync(datos, cancelacion);
        return CreatedAtAction(nameof(Obtener), new { id = creada.Id }, creada);
    }

    /// <summary>Actualiza una nota.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<NotaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<NotaDto> Actualizar(int id, GuardarNotaDto datos, CancellationToken cancelacion) =>
        servicio.ActualizarAsync(id, datos, cancelacion);

    /// <summary>Elimina una nota.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id, CancellationToken cancelacion)
    {
        await servicio.EliminarAsync(id, cancelacion);
        return NoContent();
    }
}
