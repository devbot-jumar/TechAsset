using TechAsset.Domain.Common;
using TechAsset.Domain.Enums;

namespace TechAsset.Domain.Entities;

public class Asset : AuditableEntity
{
    /// <summary>Identificador único legible, p. ej. "LT-000125".</summary>
    public string AssetTag { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? SerialNumber { get; set; }
    public string? Manufacturer { get; set; }
    public string? Model { get; set; }

    public DateOnly? PurchaseDate { get; set; }
    public decimal? PurchaseCost { get; set; }
    public string? Supplier { get; set; }
    public DateOnly? WarrantyExpirationDate { get; set; }

    public AssetStatus Status { get; set; } = AssetStatus.Available;
    public string? Notes { get; set; }

    public Guid AssetCategoryId { get; set; }
    public AssetCategory? AssetCategory { get; set; }

    public Guid? LocationId { get; set; }
    public Location? Location { get; set; }

    public ICollection<AssetAssignment> Assignments { get; set; } = new List<AssetAssignment>();
    public ICollection<AssetStatusHistory> StatusHistory { get; set; } = new List<AssetStatusHistory>();
}
