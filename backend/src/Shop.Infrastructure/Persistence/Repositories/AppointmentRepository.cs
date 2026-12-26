using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Shop.Application.Appointments;
using Shop.Domain.Appointments;

namespace Shop.Infrastructure.Persistence.Repositories;

public sealed class AppointmentRepository(ShopDbContext dbContext) : IAppointmentRepository
{
    public Task<List<AppointmentSlot>> ListBookedAsync(DateOnly from, CancellationToken cancellationToken) =>
        dbContext.Appointments
            .Where(a => a.Date >= from)
            .Select(a => new AppointmentSlot(a.Date, a.Time))
            .ToListAsync(cancellationToken);

    public Task<int> CountByEmailAsync(string email, DateOnly from, CancellationToken cancellationToken) =>
        dbContext.Appointments
            .Where(a => a.Date >= from && a.Email == email)
            .CountAsync(cancellationToken);

    public async Task<bool> TryAddAsync(Appointment appointment, CancellationToken cancellationToken)
    {
        dbContext.Appointments.Add(appointment);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }
        // 2601 und 2627: Zwei Kunden wollten gleichzeitig dieselbe Zeit, der Unique-Index lässt einen durch.
        catch (DbUpdateException e) when (e.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return false;
        }
    }
}
