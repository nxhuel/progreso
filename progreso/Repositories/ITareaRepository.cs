using progreso.Models;

namespace progreso.Repositories;

/// <summary>Acceso a datos de tareas. Solo persiste, no tiene reglas de negocio.</summary>
public interface ITareaRepository
{
    Task<IReadOnlyList<Tarea>> ListarAsync(bool? finalizado, int salto, int cantidad, CancellationToken cancellationToken);
    Task<Tarea?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task<Tarea> CrearAsync(Tarea tarea, CancellationToken cancellationToken);
    Task<Tarea?> ActualizarAsync(Tarea tarea, CancellationToken cancellationToken);
    Task<Tarea?> CambiarEstadoAsync(int id, bool finalizado, string historial, CancellationToken cancellationToken);
    Task<bool> EliminarAsync(int id, CancellationToken cancellationToken);
}
