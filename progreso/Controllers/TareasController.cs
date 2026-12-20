using Microsoft.AspNetCore.Mvc;
using progreso.Dtos;
using progreso.Services;

namespace progreso.Controllers;

/// <summary>
/// CRUD de tareas. El controller solo traduce HTTP ⇄ servicio:
/// la validación de los DTOs la hace [ApiController] automáticamente (400).
/// </summary>
[ApiController]
[Route("api/tareas")]
[Produces("application/json")]
public sealed class TareasController(ITareaService servicio) : ControllerBase
{
    /// <summary>Lista tareas, opcionalmente filtradas por estado y paginadas.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<TareaRespuestaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<TareaRespuestaDto>>> Listar([FromQuery] FiltroTareasDto filtro, CancellationToken cancellationToken)
    {
        var tareas = await servicio.ListarAsync(filtro, cancellationToken);
        return Ok(tareas);
    }

    /// <summary>Obtiene una tarea por su id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<TareaRespuestaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TareaRespuestaDto>> ObtenerPorId(int id, CancellationToken cancellationToken)
    {
        var tarea = await servicio.ObtenerPorIdAsync(id, cancellationToken);
        return tarea is null ? NotFound() : Ok(tarea);
    }

    /// <summary>Crea una tarea nueva (queda pendiente).</summary>
    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType<TareaRespuestaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TareaRespuestaDto>> Crear(CrearTareaDto dto, CancellationToken cancellationToken)
    {
        var creada = await servicio.CrearAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creada.Id }, creada);
    }

    /// <summary>Reemplaza todos los datos de una tarea.</summary>
    [HttpPut("{id:int}")]
    [Consumes("application/json")]
    [ProducesResponseType<TareaRespuestaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TareaRespuestaDto>> Actualizar(
        int id, ActualizarTareaDto dto, CancellationToken cancellationToken)
    {
        var actualizada = await servicio.ActualizarAsync(id, dto, cancellationToken);
        return actualizada is null ? NotFound() : Ok(actualizada);
    }

    /// <summary>Marca una tarea como finalizada o la vuelve a pendiente.</summary>
    [HttpPatch("{id:int}/estado")]
    [Consumes("application/json")]
    [ProducesResponseType<TareaRespuestaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TareaRespuestaDto>> CambiarEstado(
        int id, CambiarEstadoTareaDto dto, CancellationToken cancellationToken)
    {
        var tarea = await servicio.CambiarEstadoAsync(id, dto.Finalizado!.Value, cancellationToken);
        return tarea is null ? NotFound() : Ok(tarea);
    }

    /// <summary>Elimina una tarea.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id, CancellationToken cancellationToken)
    {
        var eliminada = await servicio.EliminarAsync(id, cancellationToken);
        return eliminada ? NoContent() : NotFound();
    }
}
