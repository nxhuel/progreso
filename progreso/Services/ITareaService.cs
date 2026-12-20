using progreso.Dtos;

namespace progreso.Services;

/// <summary>Casos de uso de tareas. Los métodos que devuelven null indican "no existe".</summary>
public interface ITareaService
{
    Task<IReadOnlyList<TareaRespuestaDto>> ListarAsync(FiltroTareasDto filtro, CancellationToken cancellationToken);
    Task<TareaRespuestaDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task<TareaRespuestaDto> CrearAsync(CrearTareaDto dto, CancellationToken cancellationToken);
    Task<TareaRespuestaDto?> ActualizarAsync(int id, ActualizarTareaDto dto, CancellationToken cancellationToken);
    Task<TareaRespuestaDto?> CambiarEstadoAsync(int id, bool finalizado, CancellationToken cancellationToken);
    Task<bool> EliminarAsync(int id, CancellationToken cancellationToken);
}
