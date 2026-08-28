using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TechAsset.Domain.Entities;
using TechAsset.Infrastructure.Identity;

namespace TechAsset.Infrastructure.Persistence;

public class TechAssetDbContext : IdentityDbContext<ApplicationUser>
{
    public TechAssetDbContext(DbContextOptions<TechAssetDbContext> options) : base(options)
    {
    }

    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<AssetCategory> AssetCategories => Set<AssetCategory>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<AssetAssignment> AssetAssignments => Set<AssetAssignment>();
    public DbSet<AssetStatusHistory> AssetStatusHistories => Set<AssetStatusHistory>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(TechAssetDbContext).Assembly);
    }
}
