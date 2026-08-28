namespace TechAsset.Application.Common.Interfaces;

/// <summary>
/// Genera tokens de acceso para un usuario ya autenticado. Deliberadamente no depende
/// del tipo concreto de usuario de Infrastructure (ApplicationUser) para no romper la
/// dirección de dependencias de Clean Architecture (Application no referencia Infrastructure).
/// </summary>
public interface ITokenService
{
    (string Token, DateTime ExpiresAtUtc) GenerateAccessToken(string userId, string email, IEnumerable<string> roles);
}
