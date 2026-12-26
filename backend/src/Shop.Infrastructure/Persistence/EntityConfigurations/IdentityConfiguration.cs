using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Application.Identity;
using Shop.Infrastructure.Identity;

namespace Shop.Infrastructure.Persistence.EntityConfigurations;

/// <summary>Ordnet die Identity-Tabellen dem Schema "identity" zu, ohne das Präfix "AspNet".</summary>
internal sealed class IdentityConfiguration :
    IEntityTypeConfiguration<ApplicationUser>,
    IEntityTypeConfiguration<IdentityRole<long>>,
    IEntityTypeConfiguration<IdentityUserRole<long>>,
    IEntityTypeConfiguration<IdentityUserClaim<long>>,
    IEntityTypeConfiguration<IdentityUserLogin<long>>,
    IEntityTypeConfiguration<IdentityUserToken<long>>,
    IEntityTypeConfiguration<IdentityRoleClaim<long>>
{
    private const string Schema = "identity";

    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.ToTable("Users", Schema);
        builder.Property(u => u.PasswordHash).HasMaxLength(256);
        builder.Property(u => u.SecurityStamp).HasMaxLength(64);
        builder.Property(u => u.ConcurrencyStamp).HasMaxLength(64);
        builder.Property(u => u.PhoneNumber).HasMaxLength(30);
    }

    public void Configure(EntityTypeBuilder<IdentityRole<long>> builder)
    {
        builder.ToTable("Roles", Schema);
        builder.Property(r => r.ConcurrencyStamp).HasMaxLength(64);

        // Feste Werte, sonst würde jede Migration die Rollen erneut ändern.
        builder.HasData(
            CreateRole(1, Roles.Customer, "6f3b0c1e-7a52-4c1d-9d0e-1b6a5f0c2a01"),
            CreateRole(2, Roles.Staff, "6f3b0c1e-7a52-4c1d-9d0e-1b6a5f0c2a02"),
            CreateRole(3, Roles.Admin, "6f3b0c1e-7a52-4c1d-9d0e-1b6a5f0c2a03"));
    }

    public void Configure(EntityTypeBuilder<IdentityUserRole<long>> builder) =>
        builder.ToTable("UserRoles", Schema);

    public void Configure(EntityTypeBuilder<IdentityUserClaim<long>> builder) =>
        builder.ToTable("UserClaims", Schema);

    public void Configure(EntityTypeBuilder<IdentityUserLogin<long>> builder) =>
        builder.ToTable("UserLogins", Schema);

    public void Configure(EntityTypeBuilder<IdentityUserToken<long>> builder) =>
        builder.ToTable("UserTokens", Schema);

    public void Configure(EntityTypeBuilder<IdentityRoleClaim<long>> builder) =>
        builder.ToTable("RoleClaims", Schema);

    private static IdentityRole<long> CreateRole(long id, string name, string stamp) => new()
    {
        Id = id,
        Name = name,
        NormalizedName = name.ToUpperInvariant(),
        ConcurrencyStamp = stamp
    };
}
