using FluentAssertions;
using TechAsset.Domain.Entities;
using Xunit;

namespace TechAsset.Domain.Tests;

public class EmployeeTests
{
    [Fact]
    public void FullName_CombinesFirstAndLastName()
    {
        var employee = new Employee { FirstName = "Ada", LastName = "Lovelace" };

        employee.FullName.Should().Be("Ada Lovelace");
    }

    [Fact]
    public void FullName_TrimsWhenLastNameIsEmpty()
    {
        var employee = new Employee { FirstName = "Ada", LastName = "" };

        employee.FullName.Should().Be("Ada");
    }
}
