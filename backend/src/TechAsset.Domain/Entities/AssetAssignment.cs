using TechAsset.Domain.Common;

namespace TechAsset.Domain.Entities;

/// <summary>
/// Un registro de check-out/check-in. El historial completo se conserva:
/// nunca se sobreescribe, se agregan filas nuevas (ver docs/adr/0003-modelo-datos-inicial.md).
/// </summary>
public class AssetAssignment : BaseEntity
{
    public Guid AssetId { get; set; }
    public Asset? Asset { get; set; }

    public Guid EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Id del usuario (ASP.NET Core Identity) que realizó la asignación.</summary>
    public string? AssignedByUserId { get; set; }

    public DateOnly? ExpectedReturnDate { get; set; }
    public DateTime? ReturnedAt { get; set; }
    public string? ReturnCondition { get; set; }
    public string? Notes { get; set; }

    /// <summary>true mientras el activo sigue en poder del empleado (no se ha hecho check-in).</summary>
    public bool IsActive => ReturnedAt == null;
}
