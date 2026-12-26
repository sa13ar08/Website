using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Appointments;

namespace Shop.Infrastructure.Persistence.EntityConfigurations;

internal sealed class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("Appointments", "scheduling");

        builder.Property(a => a.Time).HasPrecision(0);
        // Als Text gespeichert, damit die Werte auch in SQL lesbar sind.
        builder.Property(a => a.Topic).HasConversion<string>().HasMaxLength(20);
        builder.Property(a => a.Message).HasMaxLength(1000);
        builder.Property(a => a.Name).HasMaxLength(200);
        builder.Property(a => a.Email).HasMaxLength(256);
        builder.Property(a => a.Phone).HasMaxLength(30);

        // Die Datenbank garantiert: Jede Zeit wird nur einmal vergeben.
        builder.HasIndex(a => new { a.Date, a.Time }).IsUnique();
    }
}
