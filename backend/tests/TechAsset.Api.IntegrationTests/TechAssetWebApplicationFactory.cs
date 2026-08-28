using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;
using TechAsset.Infrastructure.Persistence;
using Xunit;

namespace TechAsset.Api.IntegrationTests;

/// <summary>
/// Levanta un contenedor real de PostgreSQL (Testcontainers) por cada corrida de pruebas
/// de integración, en vez de usar un proveedor EF Core in-memory. Así las pruebas validan
/// restricciones reales (unique constraints, foreign keys), alineado con el objetivo de
/// integridad de datos del proyecto (ver docs/adr/0001-decisiones-iniciales.md).
/// </summary>
public class TechAssetWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:18-alpine")
        .WithDatabase("techasset_test")
        .WithUsername("techasset_test")
        .WithPassword("techasset_test")
        .Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Fuerza Development para que Program.cs siembre los roles base (Admin/ITStaff/Employee)
        // al arrancar, igual que en desarrollo local.
        builder.UseEnvironment("Development");

        builder.ConfigureAppConfiguration((_, configBuilder) =>
        {
            // Config de JWT propia de las pruebas: no depende de appsettings.Development.json
            // del desarrollador, para que las pruebas no se rompan si alguien cambia ese archivo.
            configBuilder.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Issuer"] = "https://tests.local",
                ["Jwt:Audience"] = "techasset-api-tests",
                ["Jwt:SigningKey"] = "test-signing-key-only-for-integration-tests-0000000000",
                ["Jwt:ExpirationMinutes"] = "60",
            });
        });

        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<TechAssetDbContext>));
            if (descriptor is not null)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<TechAssetDbContext>(options =>
                options.UseNpgsql(_postgres.GetConnectionString()));
        });
    }

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();

        // Acceder a Services fuerza el arranque del host ahora mismo (no en el primer test que
        // llame a CreateClient()): Program.cs ya se encarga de migrar la base y sembrar roles
        // en Development, así que no hace falta repetirlo aquí.
        _ = Services;
    }

    public new async Task DisposeAsync()
    {
        await _postgres.DisposeAsync();
        await base.DisposeAsync();
    }
}
