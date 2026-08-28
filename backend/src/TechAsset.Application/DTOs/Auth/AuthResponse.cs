namespace TechAsset.Application.DTOs.Auth;

public record AuthResponse(string Token, DateTime ExpiresAtUtc, string Email, IReadOnlyList<string> Roles);
