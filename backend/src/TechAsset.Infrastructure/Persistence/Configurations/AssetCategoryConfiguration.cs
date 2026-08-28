using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechAsset.Domain.Entities;

namespace TechAsset.Infrastructure.Persistence.Configurations;

public class AssetCategoryConfiguration : IEntityTypeConfiguration<AssetCategory>
{
    public void Configure(EntityTypeBuilder<AssetCategory> builder)
    {
        builder.ToTable("AssetCategories");

        builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
        builder.Property(c => c.Code).IsRequired().HasMaxLength(50);
        builder.Property(c => c.Description).HasMaxLength(500);

        builder.HasIndex(c => c.Code).IsUnique();

        // Semilla con las categorías de ejemplo del alcance del proyecto.
        // GUIDs fijos y deterministas para que la migración sea reproducible.
        builder.HasData(
            new AssetCategory { Id = Guid.Parse("00000000-0000-0000-0000-000000000001"), Name = "Laptop", Code = "LAPTOP" },
            new AssetCategory { Id = Guid.Parse("00000000-0000-0000-0000-000000000002"), Name = "Desktop", Code = "DESKTOP" },
            new AssetCategory { Id = Guid.Parse("00000000-0000-0000-0000-000000000003"), Name = "Monitor", Code = "MONITOR" },
            new AssetCategory { Id = Guid.Parse("00000000-0000-0000-0000-000000000004"), Name = "Tablet", Code = "TABLET" },
            new AssetCategory { Id = Guid.Parse("00000000-0000-0000-0000-000000000005"), Name = "Smartphone", Code = "SMARTPHONE" },
            new AssetCategory { Id = Guid.Parse("00000000-0000-0000-0000-000000000006"), Name = "Keyboard", Code = "KEYBOARD" },
            new AssetCategory { Id = Guid.Parse("00000000-0000-0000-0000-000000000007"), Name = "Mouse", Code = "MOUSE" },
            new AssetCategory { Id = Guid.Parse("00000000-0000-0000-0000-000000000008"), Name = "Camera", Code = "CAMERA" },
            new AssetCategory { Id = Guid.Parse("00000000-0000-0000-0000-000000000009"), Name = "Headset", Code = "HEADSET" },
            new AssetCategory { Id = Guid.Parse("00000000-0000-0000-0000-000000000010"), Name = "Printer", Code = "PRINTER" },
            new AssetCategory { Id = Guid.Parse("00000000-0000-0000-0000-000000000011"), Name = "Docking Station", Code = "DOCKING_STATION" },
            new AssetCategory { Id = Guid.Parse("00000000-0000-0000-0000-000000000012"), Name = "Network Equipment", Code = "NETWORK_EQUIPMENT" },
            new AssetCategory { Id = Guid.Parse("00000000-0000-0000-0000-000000000013"), Name = "Adapter", Code = "ADAPTER" },
            new AssetCategory { Id = Guid.Parse("00000000-0000-0000-0000-000000000014"), Name = "Cable", Code = "CABLE" },
            new AssetCategory { Id = Guid.Parse("00000000-0000-0000-0000-000000000015"), Name = "Other", Code = "OTHER" }
        );
    }
}
