using AudiSoft.Notas.Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace AudiSoft.Notas.Tests;

/// <summary>Levanta la API completa con SQLite en memoria, sin tocar SQL Server.</summary>
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _conexion = new("DataSource=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureTestServices(servicios =>
        {
            servicios.RemoveAll<DbContextOptions<NotasDbContext>>();
            servicios.RemoveAll<IDbContextOptionsConfiguration<NotasDbContext>>();
            servicios.AddDbContext<NotasDbContext>(opciones => opciones.UseSqlite(_conexion));
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        _conexion.Open();
        var host = base.CreateHost(builder);
        using var alcance = host.Services.CreateScope();
        alcance.ServiceProvider.GetRequiredService<NotasDbContext>().Database.EnsureCreated();
        return host;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _conexion.Dispose();
        }
    }
}
