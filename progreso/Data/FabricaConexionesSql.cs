using Microsoft.Data.SqlClient;

namespace progreso.Data;

/// <summary>
/// Crea conexiones a SQL Server. SqlClient usa connection pooling por defecto,
/// así que abrir y cerrar una conexión por operación es lo correcto y barato.
/// </summary>
public sealed class FabricaConexionesSql(string cadenaConexion) : IFabricaConexiones
{
    public async Task<SqlConnection> CrearConexionAbiertaAsync(CancellationToken cancellationToken)
    {
        var conexion = new SqlConnection(cadenaConexion);
        try
        {
            await conexion.OpenAsync(cancellationToken);
            return conexion;
        }
        catch
        {
            await conexion.DisposeAsync();
            throw;
        }
    }
}
