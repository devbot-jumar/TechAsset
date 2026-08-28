using FluentAssertions;
using Moq;
using TechAsset.Application.Common.Interfaces;
using Xunit;

namespace TechAsset.Application.Tests;

/// <summary>
/// Ejemplo de patrón para testear código de Application que depende de ITokenService,
/// usando Moq. Sirve de referencia para cuando se agreguen casos de uso reales
/// (validadores, servicios de negocio) a este proyecto.
/// </summary>
public class TokenServiceUsageExampleTests
{
    [Fact]
    public void ExampleConsumer_UsesTokenService_ToBuildResponse()
    {
        var tokenServiceMock = new Mock<ITokenService>();
        tokenServiceMock
            .Setup(s => s.GenerateAccessToken("user-1", "ada@example.com", It.IsAny<IEnumerable<string>>()))
            .Returns(("fake-jwt-token", DateTime.UtcNow.AddHours(1)));

        var (token, expiresAtUtc) = tokenServiceMock.Object.GenerateAccessToken(
            "user-1", "ada@example.com", new[] { "Employee" });

        token.Should().Be("fake-jwt-token");
        expiresAtUtc.Should().BeAfter(DateTime.UtcNow);
    }
}
