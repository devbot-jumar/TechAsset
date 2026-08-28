using TechAsset.Domain.Common;

namespace TechAsset.Domain.Entities;

/// <summary>
/// Catálogo editable de categorías de activos (Laptop, Monitor, Teclado, ...).
/// Ver docs/adr/0003-modelo-datos-inicial.md: se modela como tabla, no como enum,
/// para que un administrador pueda agregar categorías nuevas sin desplegar código.
/// </summary>
public class AssetCategory : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }

    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
}
