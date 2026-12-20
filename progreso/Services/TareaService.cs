using progreso.Dtos;
using progreso.Models;
using progreso.Repositories;

namespace progreso.Services;

/// <summary>
/// Reglas de negocio de tareas: normaliza textos, arma el historial y
/// traduce entre DTOs y entidad. No sabe nada de HTTP ni de SQL.
/// </summary>
public sealed class TareaService(ITareaRepository repositorio, TimeProvider reloj) : ITareaService
{
    private const int LargoMaximoHistorial = 255;

    public async Task<IReadOnlyList<TareaRespuestaDto>> ListarAsync(FiltroTareasDto filtro, CancellationToken cancellationToken)
    {
        var salto = (filtro.Pagina - 1) * filtro.TamanioPagina;
        var tareas = await repositorio.ListarAsync(filtro.Finalizado, salto, filtro.TamanioPagina, cancellationToken);
        return tareas.Select(TareaRespuestaDto.DesdeEntidad).ToList();
    }

    public async Task<TareaRespuestaDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        var tarea = await repositorio.ObtenerPorIdAsync(id, cancellationToken);
        return tarea is null ? null : TareaRespuestaDto.DesdeEntidad(tarea);
    }

    public async Task<TareaRespuestaDto> CrearAsync(CrearTareaDto dto, CancellationToken cancellationToken)
    {
        var nueva = new Tarea
        {
            Titulo = dto.Titulo.Trim(),
            Descripcion = Normalizar(dto.Descripcion),
            Finalizado = false,
            Historial = RegistrarEvento("Creada"),
        };

        var creada = await repositorio.CrearAsync(nueva, cancellationToken);
        return TareaRespuestaDto.DesdeEntidad(creada);
    }

    public async Task<TareaRespuestaDto?> ActualizarAsync(int id, ActualizarTareaDto dto, CancellationToken cancellationToken)
    {
        var cambios = new Tarea
        {
            Id = id,
            Titulo = dto.Titulo.Trim(),
            Descripcion = Normalizar(dto.Descripcion),
            Finalizado = dto.Finalizado,
            Historial = RegistrarEvento("Actualizada"),
        };

        var actualizada = await repositorio.ActualizarAsync(cambios, cancellationToken);
        return actualizada is null ? null : TareaRespuestaDto.DesdeEntidad(actualizada);
    }

    public async Task<TareaRespuestaDto?> CambiarEstadoAsync(int id, bool finalizado, CancellationToken cancellationToken)
    {
        var evento = RegistrarEvento(finalizado ? "Finalizada" : "Reabierta");
        var tarea = await repositorio.CambiarEstadoAsync(id, finalizado, evento, cancellationToken);
        return tarea is null ? null : TareaRespuestaDto.DesdeEntidad(tarea);
    }

    public Task<bool> EliminarAsync(int id, CancellationToken cancellationToken) =>
        repositorio.EliminarAsync(id, cancellationToken);

    // TimeProvider (en lugar de DateTime.Now) permite fijar la hora en tests.
    private string RegistrarEvento(string evento)
    {
        var texto = $"{reloj.GetLocalNow():yyyy-MM-dd HH:mm:ss} - {evento}";
        return texto.Length <= LargoMaximoHistorial ? texto : texto[..LargoMaximoHistorial];
    }

    private static string? Normalizar(string? texto) =>
        string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
}
