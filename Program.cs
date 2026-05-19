using Microsoft.EntityFrameworkCore;
using ApiPersona.Application.Interfaces;
using ApiPersona.Application.Services;
using ApiPersona.Infrastructure.Repositories;
using ApiPersona.Infrastructure.Context; 

var builder = WebApplication.CreateBuilder(args);

// varible cadena de conexion
var conectionString = builder.Configuration.GetConnectionString("ConnectionString");

#region Inyección de dependencias - servicios
//registro servicio
builder.Services.AddDbContext<AppDBContext>(options =>
    options.UseSqlServer(conectionString)
);

// Registramos el Repositorio (Capa de Infraestructura) bajo su interfaz (Capa de Aplicación)
//Che, cuando alguien te pida un IPersonRepository, dale un PersonRepository
builder.Services.AddScoped<IPersonRepository, PersonRepository>();

//cuando pidan un PersonService, creá uno
// Registramos el Servicio de Aplicación
builder.Services.AddScoped<PersonService>();
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

#endregion
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// --- BLOQUE DE MIGRACIÓN AUTOMÁTICA CON RETRY POLICY ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDBContext>(); // Cambialo por tu DbContext real

    int maxRetries = 8;       // Cantidad máxima de intentos
    int delayInSeconds = 7;   // Cuánto tiempo esperar entre intentos

    for (int retry = 1; retry <= maxRetries; retry++)
    {
        try
        {
            Console.WriteLine($"--> [Intento {retry}/{maxRetries}] Revisando conexión y aplicando migraciones...");

            // Si la DB no está lista, esto va a fallar y saltar al catch
            await context.Database.MigrateAsync();

            Console.WriteLine("--> ¡Migraciones aplicadas con éxito en el contenedor!");
            break; // Si tuvo éxito, rompemos el bucle 'for' para que la API arranque normalmente
        }
        catch (Exception ex)
        {
            if (retry == maxRetries)
            {
                // Si ya agotó todos los intentos, mostramos el error final
                Console.WriteLine($"--> [ERROR FINAL] No se pudo conectar a SQL Server después de {maxRetries} intentos: {ex.Message}");
            }
            else
            {
                // Si falló pero quedan intentos, avisa, espera los segundos configurados y vuelve a arrancar el bucle
                Console.WriteLine($"--> SQL Server aún no está listo ({ex.Message}). Reintentando en {delayInSeconds} segundos...");
                await Task.Delay(TimeSpan.FromSeconds(delayInSeconds));
            }
        }
    }
}
// --------------------------------------------------------

app.Run();