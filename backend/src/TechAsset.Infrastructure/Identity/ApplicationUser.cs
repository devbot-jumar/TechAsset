using Microsoft.AspNetCore.Identity;

namespace TechAsset.Infrastructure.Identity;

/// <summary>
/// Usuario de ASP.NET Core Identity. Se extiende con DisplayName; roles y permisos
/// más finos se agregan en el paso de autenticación (docs/adr pendiente del Paso 5).
/// </summary>
public class ApplicationUser : IdentityUser
{
    public string? DisplayName { get; set; }
}
