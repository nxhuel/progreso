using System.ComponentModel.DataAnnotations;

namespace progreso.Dtos;

/// <summary>Datos para reemplazar una tarea completa (PUT).</summary>
public sealed class ActualizarTareaDto
{
    /// <summary>Título de la tarea (obligatorio, máx. 255).</summary>
    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(255, ErrorMessage = "El título no puede superar los 255 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    /// <summary>Descripción opcional (máx. 255).</summary>
    [StringLength(255, ErrorMessage = "La descripción no puede superar los 255 caracteres.")]
    public string? Descripcion { get; set; }

    /// <summary>Indica si la tarea está finalizada.</summary>
    public bool Finalizado { get; set; }
}
