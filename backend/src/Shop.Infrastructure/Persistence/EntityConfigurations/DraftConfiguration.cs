using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Configurator;
using Shop.Infrastructure.Identity;

namespace Shop.Infrastructure.Persistence.EntityConfigurations;

/// <summary>Gespeicherte Entwürfe. Mit dem Konto verschwinden auch seine Entwürfe.</summary>
internal sealed class DraftConfiguration :
    IEntityTypeConfiguration<Configuration>,
    IEntityTypeConfiguration<ConfigurationSelection>,
    IEntityTypeConfiguration<ConfigurationMeasurement>
{
    private const string Schema = "configurator";

    public void Configure(EntityTypeBuilder<Configuration> builder)
    {
        builder.ToTable("Configurations", Schema, table =>
            table.HasCheckConstraint("CK_Configurations_Owner",
                "([UserId] IS NOT NULL AND [GuestTokenHash] IS NULL) OR ([UserId] IS NULL AND [GuestTokenHash] IS NOT NULL)"));
        builder.Property(c => c.GuestTokenHash).HasMaxLength(64).IsFixedLength().IsUnicode(false);
        builder.HasIndex(c => c.PublicId).IsUnique();
        builder.HasIndex(c => c.GuestTokenHash);

        builder.HasOne<ApplicationUser>().WithMany()
            .HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(c => c.Product).WithMany()
            .HasForeignKey(c => c.ProductId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(c => c.Fabric).WithMany()
            .HasForeignKey(c => c.FabricId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(c => c.Selections).WithOne()
            .HasForeignKey(s => s.ConfigurationId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(c => c.Measurements).WithOne()
            .HasForeignKey(m => m.ConfigurationId).OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<ConfigurationSelection> builder)
    {
        builder.ToTable("ConfigurationSelections", Schema, table =>
            table.HasCheckConstraint("CK_ConfigurationSelections_Answer",
                "([OptionValueId] IS NOT NULL AND [TextValue] IS NULL) OR ([OptionValueId] IS NULL AND [TextValue] IS NOT NULL)"));
        builder.HasKey(s => new { s.ConfigurationId, s.OptionGroupId });
        builder.Property(s => s.TextValue).HasMaxLength(500);

        builder.HasOne(s => s.Group).WithMany()
            .HasForeignKey(s => s.OptionGroupId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(s => s.Value).WithMany()
            .HasForeignKey(s => s.OptionValueId).OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<ConfigurationMeasurement> builder)
    {
        builder.ToTable("ConfigurationMeasurements", Schema, table =>
            table.HasCheckConstraint("CK_ConfigurationMeasurements_ValueCm", "[ValueCm] > 0"));
        builder.HasKey(m => new { m.ConfigurationId, m.MeasurementDefinitionId });
        builder.Property(m => m.ValueCm).HasPrecision(5, 1);
        builder.HasOne(m => m.Definition).WithMany()
            .HasForeignKey(m => m.MeasurementDefinitionId).OnDelete(DeleteBehavior.Restrict);
    }
}
