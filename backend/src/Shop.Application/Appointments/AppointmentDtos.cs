using System.ComponentModel.DataAnnotations;
using Shop.Application.Common;
using Shop.Domain.Appointments;

namespace Shop.Application.Appointments;

/// <summary>Ein Tag mit seinen freien Uhrzeiten. Ausgebuchte Tage kommen nicht vor.</summary>
public sealed record AppointmentDayDto(DateOnly Date, IReadOnlyList<TimeOnly> Times);

public sealed record BookAppointmentRequest(
    [Required(ErrorMessage = "Bitte einen Tag auswählen.")]
    DateOnly? Date,

    [Required(ErrorMessage = "Bitte eine Uhrzeit auswählen.")]
    TimeOnly? Time,

    [Required(ErrorMessage = "Bitte ein Anliegen auswählen.")]
    [EnumDataType(typeof(AppointmentTopic), ErrorMessage = "Bitte ein Anliegen auswählen.")]
    AppointmentTopic? Topic,

    [StringLength(1000, ErrorMessage = "Die Beschreibung darf höchstens 1000 Zeichen lang sein.")]
    string? Message,

    [Required(ErrorMessage = "Bitte Namen angeben.")]
    [StringLength(200, ErrorMessage = "Der Name ist zu lang.")]
    string Name,

    [Required(ErrorMessage = "Bitte E-Mail-Adresse angeben.")]
    [EmailAddress(ErrorMessage = "Die E-Mail-Adresse ist ungültig.")]
    [StringLength(256, ErrorMessage = "Die E-Mail-Adresse ist zu lang.")]
    string Email,

    [RegularExpression(ValidationPatterns.Phone, ErrorMessage = "Die Telefonnummer ist ungültig.")]
    string? Phone);

public sealed record AppointmentDto(DateOnly Date, TimeOnly Time, AppointmentTopic Topic);
