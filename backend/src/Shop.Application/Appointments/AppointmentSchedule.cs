using System.ComponentModel.DataAnnotations;
using Shop.Domain.Appointments;

namespace Shop.Application.Appointments;

/// <summary>
/// Regeln für die Terminvergabe aus dem Abschnitt "Appointments" der appsettings.json.
/// Berechnet daraus, welche Termine grundsätzlich angeboten werden.
/// </summary>
public sealed class AppointmentSchedule
{
    public const string SectionName = "Appointments";

    /// <summary>Zeitzone des Geschäfts, z. B. "Europe/Vienna".</summary>
    [Required]
    public string TimeZone { get; init; } = "";

    [Range(10, 240)]
    public int SlotMinutes { get; init; }

    /// <summary>So viele Stunden vorher muss ein Termin spätestens gebucht sein.</summary>
    [Range(0, 336)]
    public int MinNoticeHours { get; init; }

    [Range(1, 90)]
    public int DaysAhead { get; init; }

    [MinLength(1)]
    public OpeningHours[] OpeningHours { get; init; } = [];

    /// <summary>Feiertage und Urlaub.</summary>
    public DateOnly[] ClosedDates { get; init; } = [];

    public DateTime ToLocalTime(DateTimeOffset time) =>
        TimeZoneInfo.ConvertTime(time, TimeZoneInfo.FindSystemTimeZoneById(TimeZone)).DateTime;

    public IEnumerable<AppointmentSlot> GetSlots(DateTime localNow)
    {
        var earliest = localNow.AddHours(MinNoticeHours);
        var today = DateOnly.FromDateTime(localNow);

        for (var date = today; date <= today.AddDays(DaysAhead); date = date.AddDays(1))
        {
            if (ClosedDates.Contains(date))
            {
                continue;
            }

            foreach (var hours in OpeningHours.Where(h => h.Days.Contains(date.DayOfWeek)).OrderBy(h => h.From))
            {
                var start = date.ToDateTime(hours.From);
                var closing = date.ToDateTime(hours.To);

                // Der Termin muss vor der Schließzeit zu Ende sein.
                for (; start.AddMinutes(SlotMinutes) <= closing; start = start.AddMinutes(SlotMinutes))
                {
                    if (start >= earliest)
                    {
                        yield return new AppointmentSlot(date, TimeOnly.FromDateTime(start));
                    }
                }
            }
        }
    }
}

/// <summary>Öffnungszeit für einen oder mehrere Wochentage. Eine Mittagspause ergibt zwei Einträge.</summary>
public sealed class OpeningHours
{
    public DayOfWeek[] Days { get; init; } = [];
    public TimeOnly From { get; init; }
    public TimeOnly To { get; init; }
}
