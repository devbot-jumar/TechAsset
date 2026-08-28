using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechAsset.Domain.Entities;

namespace TechAsset.Infrastructure.Persistence.Configurations;

public class AssetConfiguration : IEntityTypeConfiguration<Asset>
{
    public void Configure(EntityTypeBuilder<Asset> builder)
    {
        builder.ToTable("Assets");

        builder.Property(a => a.AssetTag).IsRequired().HasMaxLength(50);
        builder.Property(a => a.Name).IsRequired().HasMaxLength(200);
        builder.Property(a => a.SerialNumber).HasMaxLength(150);
        builder.Property(a => a.Manufacturer).HasMaxLength(150);
        builder.Property(a => a.Model).HasMaxLength(150);
        builder.Property(a => a.Supplier).HasMaxLength(150);
        builder.Property(a => a.Notes).HasMaxLength(2000);
        builder.Property(a => a.PurchaseCost).HasColumnType("numeric(12,2)");

        // Estados como texto (no int) para que el historial sea legible directamente en SQL.
        builder.Property(a => a.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.HasIndex(a => a.AssetTag).IsUnique();
        builder.HasIndex(a => a.SerialNumber);

        builder.HasOne(a => a.AssetCategory)
            .WithMany(c => c.Assets)
            .HasForeignKey(a => a.AssetCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Location)
            .WithMany(l => l.Assets)
            .HasForeignKey(a => a.LocationId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
