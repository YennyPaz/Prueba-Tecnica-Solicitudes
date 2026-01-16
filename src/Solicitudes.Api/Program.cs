using Microsoft.EntityFrameworkCore;
using Solicitudes.Application.Interfaces;
using Solicitudes.Application.Services;
using Solicitudes.Infrastructure.Persistence;
using Solicitudes.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddEnvironmentVariables();

var connectionString = builder.Configuration.GetConnectionString("Default");
Console.WriteLine($"DEBUG: Connection String = {connectionString}");
if (string.IsNullOrEmpty(connectionString))
{

    throw new InvalidOperationException("error cadena de conexion.");
}

builder.Services.AddDbContext<SolicitudDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddControllers();

builder.Services.AddDbContext<SolicitudDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<SolicitudService>();
builder.Services.AddScoped<ISolicitudRepository, SolicitudRepository>();

// Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    var context = services.GetRequiredService<SolicitudDbContext>(); 

    int retries = 10; // Número de intentos
    while (retries > 0)
    {
        try
        {
            logger.LogInformation("Intentando conectar con SQL Server para migraciones...");
            context.Database.Migrate();
            logger.LogInformation("Base de datos migrada");
            break; 
        }
        catch (Exception ex)
        {
            retries--;
            logger.LogWarning($"SQL Server no está listo todavía. Reintentando... ({retries} intentos restantes)");
            logger.LogWarning($"Error: {ex.Message}");
            if (ex.InnerException != null)
            {
                logger.LogWarning($"Inner Exception: {ex.InnerException.Message}");
            }
            if (retries == 0)
            {
                logger.LogError(ex, "No se pudo conectar a SQL Server después de varios intentos.");
                throw;
            }
            Thread.Sleep(5000);
        }
    }
}
app.UseSwagger();
app.UseSwaggerUI();

// Habilitar CORS
app.UseCors("AllowAll");

app.MapControllers();

app.Run();