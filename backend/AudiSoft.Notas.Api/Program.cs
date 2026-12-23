using AudiSoft.Notas.Api.Data;
using AudiSoft.Notas.Api.Errores;
using AudiSoft.Notas.Api.Servicios;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var cadenaConexion = builder.Configuration.GetConnectionString("NotasDb")
    ?? throw new InvalidOperationException("Falta la cadena de conexión 'NotasDb' en la configuración.");

builder.Services.AddDbContext<NotasDbContext>(opciones => opciones.UseSqlServer(cadenaConexion));

builder.Services.AddScoped<EstudiantesService>();
builder.Services.AddScoped<ProfesoresService>();
builder.Services.AddScoped<NotasService>();
builder.Services.AddScoped<ResumenService>();

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ManejadorExcepciones>();
builder.Services.AddOpenApi(opciones => opciones.AddDocumentTransformer((documento, _, _) =>
{
    documento.Info.Title = "API de Notas - Prueba técnica AudiSoft";
    documento.Info.Description = "Gestión de estudiantes, profesores y notas.";
    return Task.CompletedTask;
}));

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(opciones => opciones.SwaggerEndpoint("/openapi/v1.json", "API de Notas v1"));

    // En desarrollo, la base se crea o actualiza sola al iniciar.
    using var alcance = app.Services.CreateScope();
    var contexto = alcance.ServiceProvider.GetRequiredService<NotasDbContext>();
    await contexto.Database.MigrateAsync();

    if (app.Configuration.GetValue<bool>("CargarDatosEjemplo"))
    {
        await DatosEjemplo.CargarAsync(contexto);
    }
}

app.MapControllers();

app.Run();
