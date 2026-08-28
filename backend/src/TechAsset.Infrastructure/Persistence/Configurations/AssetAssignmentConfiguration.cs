using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechAsset.Domain.Entities;

namespace TechAsset.Infrastructure.Persistence.Configurations;

public class AssetAssignmentConfiguration : IEntityTypeConfiguration<AssetAssignment>
{
    public void Configure(EntityTypeBuilder<AssetAssignment> builder)
    {
        builder.ToTable("AssetAssignments");

        // 450 = longitud estándar del Id de ASP.NET Core Identity (IdentityUser.Id).
        builder.Property(a => a.AssignedByUserId).HasMaxLength(450);
        builder.Property(a => a.ReturnCondition).HasMaxLength(500);
        builder.Property(a => a.Notes).HasMaxLength(2000);

        builder.HasOne(a => a.Asset)
            .WithMany(a => a.Assignments)
            .HasForeignKey(a => a.AssetId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Employee)
            .WithMany(e => e.Assignments)
            .HasForeignKey(a => a.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Acelera "¿qué activo tiene asignado activamente este empleado?" (ReturnedAt == null).
        builder.HasIndex(a => new { a.AssetId, a.ReturnedAt });
    }
}
