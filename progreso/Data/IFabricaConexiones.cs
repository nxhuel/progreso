using Microsoft.Data.SqlClient;

namespace progreso.Data;

/// <summary>
/// Abstrae la creación de conexiones para que los repositorios no conozcan
/// la cadena de conexión ni cómo se configura (inversión de dependencias).
/// </summary>
public interface IFabricaConexiones
{
    Task<SqlConnection> CrearConexionAbiertaAsync(CancellationToken cancellationToken);
}
