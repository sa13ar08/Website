using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Catalog;

namespace Shop.Infrastructure.Persistence.EntityConfigurations;

/// <summary>
/// Tabellen im Schema "catalog". Gelöscht wird nur vom Hauptdatensatz zu seinen Teilen;
/// verwendete Kategorien, Stoffe und Materialien lassen sich nicht löschen (Restrict).
/// </summary>
internal sealed class CatalogConfiguration :
    IEntityTypeConfiguration<Category>,
    IEntityTypeConfiguration<GarmentType>,
    IEntityTypeConfiguration<Product>,
    IEntityTypeConfiguration<ProductFabric>,
    IEntityTypeConfiguration<Fabric>,
    IEntityTypeConfiguration<Material>,
    IEntityTypeConfiguration<FabricMaterial>,
    IEntityTypeConfiguration<FabricPriceGroup>,
    IEntityTypeConfiguration<GarmentFabricPrice>
{
    private const string Schema = "catalog";

    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories", Schema);
        builder.Property(c => c.Name).HasMaxLength(100);
        builder.Property(c => c.Slug).HasMaxLength(100);
        builder.HasIndex(c => c.Slug).IsUnique();
        builder.HasOne<Category>().WithMany()
            .HasForeignKey(c => c.ParentCategoryId).OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<GarmentType> builder)
    {
        builder.ToTable("GarmentTypes", Schema, table =>
            table.HasCheckConstraint("CK_GarmentTypes_RequiredFabricMeters", "[RequiredFabricMeters] > 0"));
        builder.Property(g => g.Code).HasMaxLength(50);
        builder.Property(g => g.Name).HasMaxLength(100);
        builder.Property(g => g.RequiredFabricMeters).HasPrecision(5, 2);
        builder.HasIndex(g => g.Code).IsUnique();
    }

    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products", Schema, table =>
            table.HasCheckConstraint("CK_Products_BasePrice", "[BasePrice] >= 0"));
        builder.Property(p => p.Name).HasMaxLength(150);
        builder.Property(p => p.Slug).HasMaxLength(150);
        builder.Property(p => p.ShortDescription).HasMaxLength(300);
        builder.Property(p => p.Description).HasMaxLength(4000);
        builder.HasIndex(p => p.Slug).IsUnique();
        builder.HasIndex(p => new { p.CategoryId, p.IsActive });
        builder.HasOne(p => p.Category).WithMany()
            .HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(p => p.GarmentType).WithMany()
            .HasForeignKey(p => p.GarmentTypeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(p => p.Fabrics).WithOne()
            .HasForeignKey(pf => pf.ProductId).OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<ProductFabric> builder)
    {
        builder.ToTable("ProductFabrics", Schema);
        builder.HasKey(pf => new { pf.ProductId, pf.FabricId });
        builder.HasOne(pf => pf.Fabric).WithMany()
            .HasForeignKey(pf => pf.FabricId).OnDelete(DeleteBehavior.Restrict);

        // Höchstens ein vorausgewählter Stoff je Produkt.
        builder.HasIndex(pf => pf.ProductId, "UX_ProductFabrics_ProductId_Default")
            .IsUnique()
            .HasFilter("[IsDefault] = 1");
    }

    public void Configure(EntityTypeBuilder<Fabric> builder)
    {
        builder.ToTable("Fabrics", Schema, table =>
        {
            table.HasCheckConstraint("CK_Fabrics_StockMeters", "[StockMeters] >= 0");
            table.HasCheckConstraint("CK_Fabrics_WeightGsm", "[WeightGsm] > 0");
        });
        builder.Property(f => f.Code).HasMaxLength(50);
        builder.Property(f => f.Name).HasMaxLength(100);
        builder.Property(f => f.Description).HasMaxLength(500);
        // Als Text gespeichert, damit die Werte auch in SQL lesbar sind.
        builder.Property(f => f.Color).HasConversion<string>().HasMaxLength(20);
        builder.Property(f => f.Pattern).HasConversion<string>().HasMaxLength(20);
        builder.Property(f => f.StockMeters).HasPrecision(8, 2);
        builder.HasIndex(f => f.Code).IsUnique();
        builder.HasOne<FabricPriceGroup>().WithMany()
            .HasForeignKey(f => f.FabricPriceGroupId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(f => f.Materials).WithOne()
            .HasForeignKey(fm => fm.FabricId).OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<Material> builder)
    {
        builder.ToTable("Materials", Schema);
        builder.Property(m => m.Name).HasMaxLength(100);
        builder.HasIndex(m => m.Name).IsUnique();
    }

    public void Configure(EntityTypeBuilder<FabricMaterial> builder)
    {
        builder.ToTable("FabricMaterials", Schema, table =>
            table.HasCheckConstraint("CK_FabricMaterials_Percentage", "[Percentage] BETWEEN 1 AND 100"));
        builder.HasKey(fm => new { fm.FabricId, fm.MaterialId });
        builder.HasOne(fm => fm.Material).WithMany()
            .HasForeignKey(fm => fm.MaterialId).OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<FabricPriceGroup> builder)
    {
        builder.ToTable("FabricPriceGroups", Schema);
        builder.Property(g => g.Code).HasMaxLength(10);
        builder.HasIndex(g => g.Code).IsUnique();
    }

    public void Configure(EntityTypeBuilder<GarmentFabricPrice> builder)
    {
        builder.ToTable("GarmentFabricPrices", Schema, table =>
            table.HasCheckConstraint("CK_GarmentFabricPrices_Surcharge", "[Surcharge] >= 0"));
        builder.HasKey(p => new { p.GarmentTypeId, p.FabricPriceGroupId });
        builder.HasOne<GarmentType>().WithMany()
            .HasForeignKey(p => p.GarmentTypeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<FabricPriceGroup>().WithMany()
            .HasForeignKey(p => p.FabricPriceGroupId).OnDelete(DeleteBehavior.Restrict);
    }
}
