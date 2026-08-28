using System;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using FluentAssertions;
using TechAsset.Application.DTOs.Auth;
using Xunit;

namespace TechAsset.Api.IntegrationTests;

public class AuthEndpointsTests : IClassFixture<TechAssetWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthEndpointsTests(TechAssetWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_ThenLogin_ReturnsToken()
    {
        var email = $"{Guid.NewGuid():N}@example.com";
        var registerRequest = new RegisterRequest(email, "P@ssw0rd123!", "Test User");

        var registerResponse = await _client.PostAsJsonAsync("/api/auth/register", registerRequest);
        registerResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var registerBody = await registerResponse.Content.ReadFromJsonAsync<AuthResponse>();
        registerBody.Should().NotBeNull();
        registerBody!.Token.Should().NotBeNullOrWhiteSpace();
        registerBody.Roles.Should().Contain("Employee");

        var loginRequest = new LoginRequest(email, "P@ssw0rd123!");
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);
        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Login_WithWrongPassword_ReturnsUnauthorized()
    {
        var email = $"{Guid.NewGuid():N}@example.com";
        await _client.PostAsJsonAsync("/api/auth/register", new RegisterRequest(email, "P@ssw0rd123!", null));

        var response = await _client.PostAsJsonAsync(
            "/api/auth/login", new LoginRequest(email, "wrong-password"));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
