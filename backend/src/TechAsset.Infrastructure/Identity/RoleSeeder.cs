using Microsoft.AspNetCore.Identity;

namespace TechAsset.Infrastructure.Identity;

/// <summary>
/// Roles base de la aplicación. Ajustar/ampliar aquí a medida que se definan permisos más finos.
/// </summary>
public static class RoleSeeder
{
    public static readonly string[] DefaultRoles = { "Admin", "ITStaff", "Employee" };

    public static async Task SeedAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in DefaultRoles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }
}
