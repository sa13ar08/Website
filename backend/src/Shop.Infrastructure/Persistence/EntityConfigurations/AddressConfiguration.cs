using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Customers;
using Shop.Infrastructure.Identity;

namespace Shop.Infrastructure.Persistence.EntityConfigurations;

internal sealed class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.ToTable("Addresses", "customer");

        builder.Property(a => a.FirstName).HasMaxLength(100);
        builder.Property(a => a.LastName).HasMaxLength(100);
        builder.Property(a => a.Company).HasMaxLength(150);
        builder.Property(a => a.Street).HasMaxLength(150);
        builder.Property(a => a.AddressLine2).HasMaxLength(150);
        builder.Property(a => a.PostalCode).HasMaxLength(10);
        builder.Property(a => a.City).HasMaxLength(100);
        builder.Property(a => a.CountryCode).HasMaxLength(2).IsFixedLength().IsUnicode(false);

        builder.HasIndex(a => a.UserId);

        // Die Datenbank garantiert: höchstens eine Standardadresse je Kunde.
        builder.HasIndex(a => a.UserId, "UX_Addresses_UserId_Default")
            .IsUnique()
            .HasFilter("[IsDefault] = 1");

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
