using progreso.Models;

namespace progreso.Dtos;

/// <summary>Tarea tal como la devuelve la API.</summary>
public sealed record TareaRespuestaDto(
    int Id,
    string? Titulo,
    string? Descripcion,
    bool Finalizado,
    string? Historial)
{
    public static TareaRespuestaDto DesdeEntidad(Tarea tarea) =>
        new(tarea.Id, tarea.Titulo, tarea.Descripcion, tarea.Finalizado, tarea.Historial);
}
