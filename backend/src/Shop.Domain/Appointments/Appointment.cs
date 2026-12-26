namespace Shop.Domain.Appointments;

public enum AppointmentTopic { Measuring, Consultation, Fitting, Alteration, Other }

/// <summary>Tag und Uhrzeit eines Termins, immer in der Ortszeit des Geschäfts.</summary>
public readonly record struct AppointmentSlot(DateOnly Date, TimeOnly Time);

/// <summary>Gebuchter Termin im Geschäft. Ein Kundenkonto ist dafür nicht nötig.</summary>
public sealed class Appointment
{
    public long Id { get; init; }
    public DateOnly Date { get; init; }
    public TimeOnly Time { get; init; }
    public AppointmentTopic Topic { get; init; }
    public string? Message { get; init; }
    public required string Name { get; init; }
    public required string Email { get; init; }
    public string? Phone { get; init; }

    /// <summary>Zeitpunkt der Buchung in UTC.</summary>
    public DateTime CreatedAt { get; init; }
}
