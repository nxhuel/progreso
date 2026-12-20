using System.ComponentModel.DataAnnotations;

namespace progreso.Dtos;

/// <summary>Filtros y paginación del listado (llegan por query string).</summary>
public sealed class FiltroTareasDto
{
    /// <summary>Filtra por estado. Si se omite, trae todas.</summary>
    public bool? Finalizado { get; set; }

    /// <summary>Número de página, empieza en 1.</summary>
    [Range(1, 100_000, ErrorMessage = "La página debe estar entre 1 y 100000.")]
    public int Pagina { get; set; } = 1;

    /// <summary>Cantidad de tareas por página (1 a 100).</summary>
    [Range(1, 100, ErrorMessage = "El tamaño de página debe estar entre 1 y 100.")]
    public int TamanioPagina { get; set; } = 20;
}
