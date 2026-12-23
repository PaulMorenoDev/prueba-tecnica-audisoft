using AudiSoft.Notas.Api.Dtos;
using AudiSoft.Notas.Api.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace AudiSoft.Notas.Api.Controllers;

[ApiController]
[Route("api/estudiantes")]
[Produces("application/json")]
public class EstudiantesController(EstudiantesService servicio) : ControllerBase
{
    /// <summary>Lista paginada, con búsqueda por nombre y orden.</summary>
    [HttpGet]
    public Task<ResultadoPaginado<EstudianteDto>> Listar([FromQuery] ConsultaPaginada parametros, CancellationToken cancelacion) =>
        servicio.ListarAsync(parametros, cancelacion);

    /// <summary>Todos los registros (id y nombre) para listas desplegables.</summary>
    [HttpGet("opciones")]
    public Task<List<OpcionDto>> ListarOpciones(CancellationToken cancelacion) =>
        servicio.ListarOpcionesAsync(cancelacion);

    /// <summary>Consulta un estudiante por su id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<EstudianteDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<EstudianteDto> Obtener(int id, CancellationToken cancelacion) =>
        servicio.ObtenerAsync(id, cancelacion);

    /// <summary>Crea un estudiante.</summary>
    [HttpPost]
    [ProducesResponseType<EstudianteDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EstudianteDto>> Crear(GuardarPersonaDto datos, CancellationToken cancelacion)
    {
        var creado = await servicio.CrearAsync(datos, cancelacion);
        return CreatedAtAction(nameof(Obtener), new { id = creado.Id }, creado);
    }

    /// <summary>Actualiza el nombre de un estudiante.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<EstudianteDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<EstudianteDto> Actualizar(int id, GuardarPersonaDto datos, CancellationToken cancelacion) =>
        servicio.ActualizarAsync(id, datos, cancelacion);

    /// <summary>Elimina un estudiante, siempre que no tenga notas asociadas.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Eliminar(int id, CancellationToken cancelacion)
    {
        await servicio.EliminarAsync(id, cancelacion);
        return NoContent();
    }
}
