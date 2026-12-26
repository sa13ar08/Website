using Shop.Application.Common;
using Shop.Application.Common.Exceptions;
using Shop.Domain.Appointments;

namespace Shop.Application.Appointments;

public interface IAppointmentService
{
    Task<IReadOnlyList<AppointmentDayDto>> ListFreeAsync(CancellationToken cancellationToken);
    Task<AppointmentDto> BookAsync(BookAppointmentRequest request, CancellationToken cancellationToken);
}

public sealed class AppointmentService(
    IAppointmentRepository repository,
    AppointmentSchedule schedule,
    TimeProvider timeProvider) : IAppointmentService
{
    // Buchen geht ohne Konto. Die Grenze verhindert, dass jemand den Kalender blockiert.
    private const int MaxOpenPerEmail = 3;

    public async Task<IReadOnlyList<AppointmentDayDto>> ListFreeAsync(CancellationToken cancellationToken) =>
        (await FindFreeSlotsAsync(LocalNow(), cancellationToken))
            .GroupBy(slot => slot.Date, slot => slot.Time)
            .Select(day => new AppointmentDayDto(day.Key, day.ToList()))
            .ToList();

    public async Task<AppointmentDto> BookAsync(
        BookAppointmentRequest request, CancellationToken cancellationToken)
    {
        var localNow = LocalNow();
        var slot = new AppointmentSlot(request.Date!.Value, request.Time!.Value);
        var topic = request.Topic!.Value;
        var message = request.Message.TrimToNull();
        var email = request.Email.Trim();

        if (topic == AppointmentTopic.Other && message is null)
        {
            throw new BusinessRuleException("message_required", "Bitte beschreiben Sie kurz Ihr Anliegen.");
        }

        if (!(await FindFreeSlotsAsync(localNow, cancellationToken)).Contains(slot))
        {
            throw SlotTaken();
        }

        var open = await repository.CountByEmailAsync(
            email, DateOnly.FromDateTime(localNow), cancellationToken);

        if (open >= MaxOpenPerEmail)
        {
            throw new BusinessRuleException(
                "appointment_limit_reached",
                $"Zu dieser E-Mail-Adresse gibt es bereits {MaxOpenPerEmail} offene Termine.");
        }

        var appointment = new Appointment
        {
            Date = slot.Date,
            Time = slot.Time,
            Topic = topic,
            Message = message,
            Name = request.Name.Trim(),
            Email = email,
            Phone = request.Phone.TrimToNull(),
            CreatedAt = timeProvider.GetUtcNow().UtcDateTime
        };

        if (!await repository.TryAddAsync(appointment, cancellationToken))
        {
            throw SlotTaken();
        }

        return new AppointmentDto(appointment.Date, appointment.Time, appointment.Topic);
    }

    private DateTime LocalNow() => schedule.ToLocalTime(timeProvider.GetUtcNow());

    private async Task<List<AppointmentSlot>> FindFreeSlotsAsync(
        DateTime localNow, CancellationToken cancellationToken)
    {
        var booked = await repository.ListBookedAsync(DateOnly.FromDateTime(localNow), cancellationToken);
        return schedule.GetSlots(localNow).Except(booked).ToList();
    }

    private static ConflictException SlotTaken() =>
        new("slot_taken", "Dieser Termin ist nicht mehr frei. Bitte wählen Sie einen anderen.");
}
