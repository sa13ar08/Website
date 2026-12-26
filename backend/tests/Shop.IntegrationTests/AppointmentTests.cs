using System.Net;
using System.Net.Http.Json;
using Shop.Application.Appointments;
using Shop.Domain.Appointments;
using Xunit;

namespace Shop.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class AppointmentTests(ApiFixture fixture)
{
    private const string Appointments = "/api/v1/appointments";

    private readonly HttpClient _client = fixture.CreateClient();

    [Fact]
    public async Task Ein_gebuchter_Termin_ist_nicht_mehr_frei()
    {
        var slot = await FirstFreeSlotAsync();

        var response = await BookAsync(slot);
        var booked = await response.Content.ReadFromJsonAsync<AppointmentDto>(ApiFixture.Json);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(slot, new AppointmentSlot(booked!.Date, booked.Time));
        Assert.NotEqual(slot, await FirstFreeSlotAsync());
    }

    [Fact]
    public async Task Gleichzeitig_bekommt_nur_einer_den_Termin()
    {
        var slot = await FirstFreeSlotAsync();

        var responses = await Task.WhenAll(BookAsync(slot), BookAsync(slot));

        Assert.Equal(
            "Conflict,Created",
            string.Join(",", responses.Select(r => r.StatusCode.ToString()).Order()));
    }

    [Fact]
    public async Task Zeiten_ausserhalb_der_Oeffnungszeit_werden_abgelehnt()
    {
        var slot = await FirstFreeSlotAsync();

        var response = await BookAsync(slot with { Time = new TimeOnly(3, 0) });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Ohne_Anliegen_gibt_es_keinen_Termin()
    {
        var slot = await FirstFreeSlotAsync();

        var withoutTopic = await _client.PostAsJsonAsync(Appointments, Request(slot) with { Topic = null });
        var withoutMessage = await _client.PostAsJsonAsync(
            Appointments, Request(slot) with { Topic = AppointmentTopic.Other });

        Assert.Equal(HttpStatusCode.BadRequest, withoutTopic.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, withoutMessage.StatusCode);
    }

    private async Task<AppointmentSlot> FirstFreeSlotAsync()
    {
        var days = await _client.GetFromJsonAsync<List<AppointmentDayDto>>($"{Appointments}/slots");
        return new AppointmentSlot(days![0].Date, days[0].Times[0]);
    }

    private Task<HttpResponseMessage> BookAsync(AppointmentSlot slot) =>
        _client.PostAsJsonAsync(Appointments, Request(slot));

    private static BookAppointmentRequest Request(AppointmentSlot slot) => new(
        slot.Date, slot.Time, AppointmentTopic.Fitting, null, "Test Kunde", $"{Guid.NewGuid():N}@example.com", null);
}
