using Insurance.Domain.Entities;
using Insurance.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Insurance.Infrastructure.Persistence.PostgreSql;

// DbContext de EF Core para PostgreSQL: Identity (usuarios) + pólizas y siniestros.
// Hereda IdentityDbContext para integrar ASP.NET Core Identity con las mismas tablas relacionales.
public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<Policy> Policies => Set<Policy>();
    public DbSet<Claim> Claims => Set<Claim>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        ConfigurePolicy(modelBuilder);
        ConfigureClaim(modelBuilder);
    }

    // Mapeo de Policy con owned types: InsuredProperty y Address anidados en la tabla policies.
    private static void ConfigurePolicy(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Policy>(entity =>
        {
            entity.ToTable("policies");
            entity.HasKey(p => p.Id);
            entity.HasIndex(p => p.UserId);
            entity.Property(p => p.Status).HasConversion<string>().HasMaxLength(32);
            entity.Property(p => p.CoverageLevel).HasConversion<string>().HasMaxLength(32);
            entity.OwnsOne(p => p.InsuredProperty, prop =>
            {
                prop.Property(x => x.Type).HasColumnName("property_type").HasConversion<string>().HasMaxLength(32);
                prop.Property(x => x.InsuredValue).HasColumnName("insured_value").HasPrecision(18, 2);
                prop.OwnsOne(x => x.Address, a =>
                {
                    a.Property(x => x.Street).HasColumnName("addr_street").HasMaxLength(256);
                    a.Property(x => x.City).HasColumnName("addr_city").HasMaxLength(120);
                    a.Property(x => x.Province).HasColumnName("addr_province").HasMaxLength(120);
                    a.Property(x => x.PostalCode).HasColumnName("addr_postal").HasMaxLength(32);
                    a.Property(x => x.Country).HasColumnName("addr_country").HasMaxLength(120);
                });
            });
        });
    }

    private static void ConfigureClaim(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Claim>(entity =>
        {
            entity.ToTable("claims");
            entity.HasKey(c => c.Id);
            entity.HasIndex(c => c.PolicyId);
            entity.HasIndex(c => c.UserId);
            entity.Property(c => c.Description).HasMaxLength(4000);
            entity.Property(c => c.ReportedAmount).HasPrecision(18, 2);
            entity.Property(c => c.Status).HasConversion<string>().HasMaxLength(32);
        });
    }
}
