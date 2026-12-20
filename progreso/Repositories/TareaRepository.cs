using System.Data;
using Microsoft.Data.SqlClient;
using progreso.Data;
using progreso.Models;

namespace progreso.Repositories;

/// <summary>
/// Repositorio con ADO.NET puro (sin ORM).
///
/// Anti inyección SQL: el texto de cada consulta es una constante y TODOS los
/// valores que vienen del usuario viajan como SqlParameter tipado. Nunca se
/// concatenan ni interpolan valores dentro del SQL.
/// </summary>
public sealed class TareaRepository(IFabricaConexiones fabricaConexiones) : ITareaRepository
{
    private const int LargoTexto = 255; // varchar(255) en la tabla

    private const string Columnas = "tar_id, tar_titulo, tar_descripcion, tar_finalizado, tar_historial";

    private const string ColumnasInsertadas = "INSERTED.tar_id, INSERTED.tar_titulo, INSERTED.tar_descripcion, INSERTED.tar_finalizado, INSERTED.tar_historial";

    public async Task<IReadOnlyList<Tarea>> ListarAsync(bool? finalizado, int salto, int cantidad, CancellationToken cancellationToken)
    {
        const string sql = $"""
            SELECT {Columnas}
            FROM dbo.tarea
            WHERE (@finalizado IS NULL OR tar_finalizado = @finalizado)
            ORDER BY tar_id
            OFFSET @salto ROWS FETCH NEXT @cantidad ROWS ONLY;
            """;

        await using var conexion = await fabricaConexiones.CrearConexionAbiertaAsync(cancellationToken);
        await using var comando = CrearComando(conexion, sql,
            Parametro("@finalizado", SqlDbType.Bit, finalizado),
            Parametro("@salto", SqlDbType.Int, salto),
            Parametro("@cantidad", SqlDbType.Int, cantidad));

        await using var lector = await comando.ExecuteReaderAsync(cancellationToken);

        var tareas = new List<Tarea>();
        while (await lector.ReadAsync(cancellationToken))
        {
            tareas.Add(Mapear(lector));
        }
        return tareas;
    }

    public Task<Tarea?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        const string sql = $"""
            SELECT {Columnas}
            FROM dbo.tarea
            WHERE tar_id = @id;
            """;

        return LeerUnaAsync(sql, cancellationToken, Parametro("@id", SqlDbType.Int, id));
    }

    public async Task<Tarea> CrearAsync(Tarea tarea, CancellationToken cancellationToken)
    {
        // OUTPUT INSERTED devuelve la fila creada (con su tar_id) en un solo viaje a la base.
        const string sql = $"""
            INSERT INTO dbo.tarea (tar_titulo, tar_descripcion, tar_finalizado, tar_historial)
            OUTPUT {ColumnasInsertadas}
            VALUES (@titulo, @descripcion, @finalizado, @historial);
            """;

        var creada = await LeerUnaAsync(sql, cancellationToken,
            Parametro("@titulo", SqlDbType.VarChar, tarea.Titulo, LargoTexto),
            Parametro("@descripcion", SqlDbType.VarChar, tarea.Descripcion, LargoTexto),
            Parametro("@finalizado", SqlDbType.Bit, tarea.Finalizado),
            Parametro("@historial", SqlDbType.VarChar, tarea.Historial, LargoTexto));

        return creada ?? throw new InvalidOperationException("El INSERT no devolvió la tarea creada.");
    }

    public Task<Tarea?> ActualizarAsync(Tarea tarea, CancellationToken cancellationToken)
    {
        // Si el id no existe, OUTPUT no devuelve filas y el método retorna null.
        const string sql = $"""
            UPDATE dbo.tarea
            SET tar_titulo = @titulo,
                tar_descripcion = @descripcion,
                tar_finalizado = @finalizado,
                tar_historial = @historial
            OUTPUT {ColumnasInsertadas}
            WHERE tar_id = @id;
            """;

        return LeerUnaAsync(sql, cancellationToken,
            Parametro("@id", SqlDbType.Int, tarea.Id),
            Parametro("@titulo", SqlDbType.VarChar, tarea.Titulo, LargoTexto),
            Parametro("@descripcion", SqlDbType.VarChar, tarea.Descripcion, LargoTexto),
            Parametro("@finalizado", SqlDbType.Bit, tarea.Finalizado),
            Parametro("@historial", SqlDbType.VarChar, tarea.Historial, LargoTexto));
    }

    public Task<Tarea?> CambiarEstadoAsync(int id, bool finalizado, string historial, CancellationToken cancellationToken)
    {
        const string sql = $"""
            UPDATE dbo.tarea
            SET tar_finalizado = @finalizado,
                tar_historial = @historial
            OUTPUT {ColumnasInsertadas}
            WHERE tar_id = @id;
            """;

        return LeerUnaAsync(sql, cancellationToken,
            Parametro("@id", SqlDbType.Int, id),
            Parametro("@finalizado", SqlDbType.Bit, finalizado),
            Parametro("@historial", SqlDbType.VarChar, historial, LargoTexto));
    }

    public async Task<bool> EliminarAsync(int id, CancellationToken cancellationToken)
    {
        const string sql = "DELETE FROM dbo.tarea WHERE tar_id = @id;";

        await using var conexion = await fabricaConexiones.CrearConexionAbiertaAsync(cancellationToken);
        await using var comando = CrearComando(conexion, sql, Parametro("@id", SqlDbType.Int, id));

        var filasAfectadas = await comando.ExecuteNonQueryAsync(cancellationToken);
        return filasAfectadas > 0;
    }

    // ---------------------------------------------------------------- helpers

    private async Task<Tarea?> LeerUnaAsync(string sql, CancellationToken cancellationToken, params SqlParameter[] parametros)
    {
        await using var conexion = await fabricaConexiones.CrearConexionAbiertaAsync(cancellationToken);
        await using var comando = CrearComando(conexion, sql, parametros);
        await using var lector = await comando.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken);

        return await lector.ReadAsync(cancellationToken) ? Mapear(lector) : null;
    }

    private static SqlCommand CrearComando(SqlConnection conexion, string sql, params SqlParameter[] parametros)
    {
        var comando = new SqlCommand(sql, conexion) { CommandType = CommandType.Text };
        comando.Parameters.AddRange(parametros);
        return comando;
    }

    /// <summary>
    /// Crea un parámetro con tipo y largo explícitos (igual que la columna):
    /// evita conversiones implícitas y que SQL Server genere un plan por cada largo distinto.
    /// </summary>
    private static SqlParameter Parametro(string nombre, SqlDbType tipo, object? valor, int largo = 0) =>
        new(nombre, tipo, largo) { Value = valor ?? DBNull.Value };

    private static Tarea Mapear(SqlDataReader lector) => new()
    {
        Id = lector.GetInt32(lector.GetOrdinal("tar_id")),
        Titulo = LeerTexto(lector, "tar_titulo"),
        Descripcion = LeerTexto(lector, "tar_descripcion"),
        Finalizado = lector.GetBoolean(lector.GetOrdinal("tar_finalizado")),
        Historial = LeerTexto(lector, "tar_historial"),
    };

    private static string? LeerTexto(SqlDataReader lector, string columna)
    {
        var indice = lector.GetOrdinal(columna);
        return lector.IsDBNull(indice) ? null : lector.GetString(indice);
    }
}
