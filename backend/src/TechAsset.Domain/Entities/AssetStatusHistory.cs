using TechAsset.Domain.Common;
using TechAsset.Domain.Enums;

namespace TechAsset.Domain.Entities;

/// <summary>
/// Traza cada cambio de estado de un activo, independiente del historial de asignaciones.
/// </summary>
public class AssetStatusHistory : BaseEntity
{
    public Guid AssetId { get; set; }
    public Asset? Asset { get; set; }

    public AssetStatus? FromStatus { get; set; }
    public AssetStatus ToStatus { get; set; }

    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    public string? ChangedByUserId { get; set; }
    public string? Notes { get; set; }
}
