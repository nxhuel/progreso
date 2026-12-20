namespace progreso.Models;

/// <summary>
/// Entidad de dominio. Representa una fila de la tabla dbo.tarea.
/// </summary>
public sealed class Tarea
{
    public int Id { get; init; }
    public string? Titulo { get; init; }
    public string? Descripcion { get; init; }
    public bool Finalizado { get; init; }

    /// <summary>Último evento registrado sobre la tarea (lo completa el servicio).</summary>
    public string? Historial { get; init; }
}
