# Progreso API – To-do list (.NET 10 + SQL Server, sin ORM)

## Cómo levantarla
1. SQL Server corriendo en Docker (puerto 1433) con la base `progreso` y la tabla `dbo.tarea`.
2. Revisá la cadena de conexión en `progreso/appsettings.Development.json`
   (usa la contraseña por defecto del compose: `SqlAdmin2024!`).
3. `dotnet run --project progreso --launch-profile https` (o F5 en Visual Studio).
4. Abrí https://localhost:7295/swagger

### Sacar la contraseña del appsettings (recomendado)
```bash
cd progreso
dotnet user-secrets set "ConnectionStrings:Progreso" "Server=localhost,1433;Database=progreso;User Id=sa;Password=TU_PASS;Encrypt=True;TrustServerCertificate=True"
```
y borrá la sección `ConnectionStrings` de `appsettings.Development.json`.
En producción: variable de entorno `ConnectionStrings__Progreso`.

## Capas (de afuera hacia adentro)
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
