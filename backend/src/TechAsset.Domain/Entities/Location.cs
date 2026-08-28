using TechAsset.Domain.Common;

namespace TechAsset.Domain.Entities;

/// <summary>
/// Ubicación física u organizacional (Headquarters, Warehouse, Meeting Room 101, Remote, ...).
/// MVP: estructura plana, sin jerarquía padre/hijo (se puede agregar más adelante sin romper el modelo).
/// </summary>
public class Location : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
