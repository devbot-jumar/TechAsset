namespace TechAsset.Domain.Enums;

/// <summary>
/// Estados del ciclo de vida de un activo (ver docs/adr/0003-modelo-datos-inicial.md).
/// Se persiste como texto en la base de datos, no como número.
/// </summary>
public enum AssetStatus
{
    Available,
    Assigned,
    InRepair,
    InMaintenance,
    Lost,
    Stolen,
    Reserved,
    Retired,
    Disposed
}
