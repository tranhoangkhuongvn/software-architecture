using Microsoft.EntityFrameworkCore;
using nShop.Shipping.Abstractions.Domain;

namespace nShop.Shipping.Api.Infrastructure.Data;
public class ShippingDbContext : DbContext
{
    public DbSet<ShippingProvider> ShippingProviders { get; set; }
    public DbSet<TenantShippingScheme> TenantShippingSchemes { get; set; }

    public ShippingDbContext()
    {
    }

    public ShippingDbContext(DbContextOptions<ShippingDbContext> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ShippingProvider>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.HandlerType).IsRequired().HasMaxLength(200);
        });
        modelBuilder.Entity<TenantShippingScheme>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.TenantId).IsRequired();
            entity.Property(e => e.ShippingProviderId).IsRequired();
            entity.Property(e => e.Options).IsRequired().HasMaxLength(500);
        });
    }
}
