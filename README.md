# Progreso API (.NET 10 + SQL Server)

## Cómo levantarla
1. SQL Server corriendo en Docker (puerto 1433) con la base `progreso` y la tabla `dbo.tarea`.
2. Revisá la cadena de conexión en `progreso/appsettings.Development.json`
3. `dotnet run --project progreso --launch-profile https` (o F5 en Visual Studio).
4. Abrí https://localhost:7295/swagger

## Capas
| Carpeta        | Responsabilidad |
|----------------|-----------------|
| `Controllers`  | HTTP: rutas, códigos de estado. Nada de lógica. |
| `Dtos`         | Contratos de entrada/salida + validación (DataAnnotations). |
| `Services`     | Reglas de negocio (normalizar textos, historial). |
| `Repositories` | SQL puro con `SqlCommand` + `SqlParameter`. |
| `Data`         | Fábrica de conexiones (aísla la cadena de conexión). |
| `Models`       | Entidad `Tarea` (mapea `dbo.tarea`). |
| `Middleware`   | Manejo global de errores → ProblemDetails. |

## Endpoints
| Método | Ruta                      | Qué hace |
|--------|---------------------------|----------|
| GET    | /api/tareas               | Lista (`?finalizado=true&pagina=1&tamanioPagina=20`) |
| GET    | /api/tareas/{id}          | Obtiene una |
| POST   | /api/tareas               | Crea |
| PUT    | /api/tareas/{id}          | Reemplaza |
| PATCH  | /api/tareas/{id}/estado   | Finaliza / reabre |
| DELETE | /api/tareas/{id}          | Elimina |
