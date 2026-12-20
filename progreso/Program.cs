using progreso.Data;
using progreso.Middleware;
using progreso.Repositories;
using progreso.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------- Configuración
// Falla al arrancar (fail fast) si no hay cadena de conexión, en vez de fallar en la primera request.
var cadenaConexion = builder.Configuration.GetConnectionString("Progreso");
if (string.IsNullOrWhiteSpace(cadenaConexion))
{
    throw new InvalidOperationException("Falta la cadena de conexión 'ConnectionStrings:Progreso' (appsettings, user-secrets o variable de entorno).");
}

// ---------------------------------------------------------------- Servicios (inyección de dependencias)
builder.Services.AddSingleton<IFabricaConexiones>(new FabricaConexionesSql(cadenaConexion));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<ITareaRepository, TareaRepository>();
builder.Services.AddScoped<ITareaService, TareaService>();

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ManejadorGlobalExcepciones>();
builder.Services.AddOpenApi(); // genera /openapi/v1.json

var app = builder.Build();

// ---------------------------------------------------------------- Pipeline HTTP
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(opciones =>
    {
        opciones.SwaggerEndpoint("/openapi/v1.json", "Progreso API v1");
        opciones.DocumentTitle = "Progreso API";
    }); // UI en /swagger
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
