using Shop.Application.Appointments;
using Shop.Domain.Appointments;
using Xunit;

namespace Shop.UnitTests.Appointments;

public sealed class AppointmentScheduleTests
{
    // Montag, 4. Jänner 2027
    private static readonly DateTime Monday = new(2027, 1, 4, 8, 0, 0);

    [Fact]
    public void Pausen_und_Ladenschluss_werden_eingehalten()
    {
        var times = Slots(Monday, daysAhead: 1).Where(s => s.Date.Day == 4).Select(s => s.Time.ToString("HH:mm"));

        Assert.Equal("09:00,09:30,13:00", string.Join(",", times));
    }

    [Fact]
    public void Die_Mindestfrist_wird_eingehalten()
    {
        var first = Slots(Monday.AddHours(1).AddMinutes(1), minNoticeHours: 24).First();

        Assert.Equal("05 09:30", $"{first.Date:dd} {first.Time:HH\\:mm}");
    }

    [Fact]
    public void Ruhetage_und_Feiertage_fehlen()
    {
        var days = Slots(Monday, daysAhead: 7).Select(s => s.Date.Day).Distinct();

        // Der 6. ist als Feiertag eingetragen, am 9. und 10. ist Wochenende.
        Assert.Equal("4,5,7,8,11", string.Join(",", days));
    }

    [Theory]
    [InlineData("2027-01-04T23:30:00Z", "2027-01-05 00:30")]
    [InlineData("2027-07-05T23:30:00Z", "2027-07-06 01:30")]
    public void Es_gilt_die_Uhrzeit_im_Geschaeft(string utc, string expected)
    {
        var local = Schedule().ToLocalTime(DateTimeOffset.Parse(utc));

        Assert.Equal(expected, local.ToString("yyyy-MM-dd HH:mm"));
    }

    private static List<AppointmentSlot> Slots(
        DateTime now, int daysAhead = 7, int minNoticeHours = 0) =>
        Schedule(daysAhead, minNoticeHours).GetSlots(now).ToList();

    private static AppointmentSchedule Schedule(int daysAhead = 7, int minNoticeHours = 0)
    {
        DayOfWeek[] weekdays =
            [DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday];

        return new AppointmentSchedule
        {
            TimeZone = "Europe/Vienna",
            SlotMinutes = 30,
            MinNoticeHours = minNoticeHours,
            DaysAhead = daysAhead,
            OpeningHours =
            [
                // Absichtlich vertauscht: Die Reihenfolge in der Datei darf keine Rolle spielen.
                new OpeningHours { Days = weekdays, From = new TimeOnly(13, 0), To = new TimeOnly(13, 45) },
                new OpeningHours { Days = weekdays, From = new TimeOnly(9, 0), To = new TimeOnly(10, 0) }
            ],
            ClosedDates = [new DateOnly(2027, 1, 6)]
        };
    }
}
