using FluentAssertions;
using TechAsset.Domain.Entities;
using Xunit;

namespace TechAsset.Domain.Tests;

public class AssetAssignmentTests
{
    [Fact]
    public void IsActive_TrueWhenNotReturned()
    {
        var assignment = new AssetAssignment();

        assignment.IsActive.Should().BeTrue();
    }

    [Fact]
    public void IsActive_FalseAfterReturn()
    {
        var assignment = new AssetAssignment { ReturnedAt = DateTime.UtcNow };

        assignment.IsActive.Should().BeFalse();
    }
}
