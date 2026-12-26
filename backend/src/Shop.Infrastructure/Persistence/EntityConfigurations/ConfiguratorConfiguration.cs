using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Catalog;
using Shop.Domain.Configurator;

namespace Shop.Infrastructure.Persistence.EntityConfigurations;

/// <summary>Tabellen im Schema "configurator". Eine Vorlage wird samt ihren Teilen gelöscht.</summary>
internal sealed class ConfiguratorConfiguration :
    IEntityTypeConfiguration<ConfigurationTemplate>,
    IEntityTypeConfiguration<ConfigurationStep>,
    IEntityTypeConfiguration<OptionGroup>,
    IEntityTypeConfiguration<OptionValue>,
    IEntityTypeConfiguration<OptionExclusion>,
    IEntityTypeConfiguration<MeasurementDefinition>,
    IEntityTypeConfiguration<TemplateMeasurement>
{
    private const string Schema = "configurator";

    public void Configure(EntityTypeBuilder<ConfigurationTemplate> builder)
    {
        builder.ToTable("ConfigurationTemplates", Schema);
        builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(t => new { t.GarmentTypeId, t.Version }).IsUnique();

        // Höchstens eine veröffentlichte Vorlage je Kleidungsart.
        builder.HasIndex(t => t.GarmentTypeId, "UX_ConfigurationTemplates_GarmentTypeId_Published")
            .IsUnique()
            .HasFilter("[Status] = N'Published'");

        builder.HasOne<GarmentType>().WithMany()
            .HasForeignKey(t => t.GarmentTypeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(t => t.Steps).WithOne()
            .HasForeignKey(s => s.TemplateId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(t => t.Exclusions).WithOne()
            .HasForeignKey(e => e.TemplateId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(t => t.Measurements).WithOne()
            .HasForeignKey(m => m.TemplateId).OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<ConfigurationStep> builder)
    {
        builder.ToTable("ConfigurationSteps", Schema);
        builder.Property(s => s.Type).HasConversion<string>().HasMaxLength(20);
        builder.Property(s => s.Title).HasMaxLength(100);
        builder.HasMany(s => s.Groups).WithOne()
            .HasForeignKey(g => g.StepId).OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<OptionGroup> builder)
    {
        builder.ToTable("OptionGroups", Schema, table =>
        {
            table.HasCheckConstraint("CK_OptionGroups_TextSurcharge", "[TextSurcharge] >= 0");
            table.HasCheckConstraint("CK_OptionGroups_TextMaxLength",
                "([Input] = N'Text' AND [TextMaxLength] > 0) OR ([Input] = N'Choice' AND [TextMaxLength] IS NULL)");
        });
        builder.Property(g => g.Code).HasMaxLength(50);
        builder.Property(g => g.Name).HasMaxLength(100);
        builder.Property(g => g.Hint).HasMaxLength(300);
        builder.Property(g => g.Input).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(g => new { g.StepId, g.Code }).IsUnique();
        builder.HasMany(g => g.Values).WithOne()
            .HasForeignKey(v => v.GroupId).OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<OptionValue> builder)
    {
        builder.ToTable("OptionValues", Schema, table =>
            table.HasCheckConstraint("CK_OptionValues_Surcharge", "[Surcharge] >= 0"));
        builder.Property(v => v.Code).HasMaxLength(50);
        builder.Property(v => v.Name).HasMaxLength(100);
        builder.HasIndex(v => new { v.GroupId, v.Code }).IsUnique();

        // Höchstens eine vorausgewählte Antwort je Frage.
        builder.HasIndex(v => v.GroupId, "UX_OptionValues_GroupId_Default")
            .IsUnique()
            .HasFilter("[IsDefault] = 1");
    }

    public void Configure(EntityTypeBuilder<OptionExclusion> builder)
    {
        builder.ToTable("OptionExclusions", Schema, table =>
            table.HasCheckConstraint("CK_OptionExclusions_Values", "[ValueId] <> [OtherValueId]"));
        builder.HasKey(e => new { e.ValueId, e.OtherValueId });
        builder.Property(e => e.Message).HasMaxLength(300);

        // Gelöscht wird über die Vorlage. Ein zweiter Löschweg wäre in SQL Server nicht erlaubt.
        builder.HasOne<OptionValue>().WithMany()
            .HasForeignKey(e => e.ValueId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<OptionValue>().WithMany()
            .HasForeignKey(e => e.OtherValueId).OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<MeasurementDefinition> builder)
    {
        builder.ToTable("MeasurementDefinitions", Schema);
        builder.Property(m => m.Code).HasMaxLength(50);
        builder.Property(m => m.Name).HasMaxLength(100);
        builder.Property(m => m.Instruction).HasMaxLength(500);
        builder.HasIndex(m => m.Code).IsUnique();
    }

    public void Configure(EntityTypeBuilder<TemplateMeasurement> builder)
    {
        builder.ToTable("TemplateMeasurements", Schema, table =>
            table.HasCheckConstraint("CK_TemplateMeasurements_Range", "[MinCm] > 0 AND [MinCm] < [MaxCm]"));
        builder.HasKey(m => new { m.TemplateId, m.MeasurementDefinitionId });
        builder.Property(m => m.MinCm).HasPrecision(5, 1);
        builder.Property(m => m.MaxCm).HasPrecision(5, 1);
        builder.HasOne(m => m.Definition).WithMany()
            .HasForeignKey(m => m.MeasurementDefinitionId).OnDelete(DeleteBehavior.Restrict);
    }
}
