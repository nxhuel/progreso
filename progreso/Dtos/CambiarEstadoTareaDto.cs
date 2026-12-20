using System.ComponentModel.DataAnnotations;

namespace progreso.Dtos;

/// <summary>Datos para marcar una tarea como finalizada o pendiente (PATCH).</summary>
public sealed class CambiarEstadoTareaDto
{
    /// <summary>true = finalizada, false = pendiente.</summary>
    [Required(ErrorMessage = "El campo 'finalizado' es obligatorio.")]
    public bool? Finalizado { get; set; }
}
