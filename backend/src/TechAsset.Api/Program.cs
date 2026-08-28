using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TechAsset.Infrastructure;
using TechAsset.Infrastructure.Identity;
using TechAsset.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// EF Core (PostgreSQL) + ASP.NET Core Identity + autenticación JWT (ver TechAsset.Infrastructure.DependencyInjection).
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Solo en desarrollo (incluye las pruebas de integración, que fuerzan este entorno):
    // aplica migraciones pendientes y siembra los roles base (Admin, ITStaff, Employee),
    // en ese orden. En otros entornos, migrar y sembrar roles son pasos explícitos de despliegue.
    using var scope = app.Services.CreateScope();

    var dbContext = scope.ServiceProvider.GetRequiredService<TechAssetDbContext>();
    await dbContext.Database.MigrateAsync();

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    await RoleSeeder.SeedAsync(roleManager);
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Necesario para que WebApplicationFactory<Program> (pruebas de integración) pueda referenciar
// esta clase: los top-level statements generan una clase Program implícita e internal.
public partial class Program { }
