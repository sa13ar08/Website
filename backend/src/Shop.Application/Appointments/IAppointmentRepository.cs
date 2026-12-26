using Shop.Domain.Appointments;

namespace Shop.Application.Appointments;

public interface IAppointmentRepository
{
    Task<List<AppointmentSlot>> ListBookedAsync(DateOnly from, CancellationToken cancellationToken);
    Task<int> CountByEmailAsync(string email, DateOnly from, CancellationToken cancellationToken);

    /// <summary>Speichert den Termin. Liefert false, wenn die Zeit inzwischen vergeben ist.</summary>
    Task<bool> TryAddAsync(Appointment appointment, CancellationToken cancellationToken);
}
