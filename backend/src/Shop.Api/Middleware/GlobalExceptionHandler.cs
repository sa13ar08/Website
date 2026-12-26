using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Shop.Application.Common.Exceptions;

namespace Shop.Api.Middleware;

/// <summary>Übersetzt alle nicht behandelten Ausnahmen in einheitliche ProblemDetails.</summary>
public sealed class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        // Der Client hat die Verbindung beendet: Das ist kein Fehler der Anwendung.
        if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
        {
            httpContext.Response.StatusCode = StatusCodes.Status499ClientClosedRequest;
            return true;
        }

        var (status, title, code, detail) = Map(exception);

        if (status == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unerwarteter Fehler bei {Method} {Path}",
                httpContext.Request.Method, httpContext.Request.Path);
        }

        httpContext.Response.StatusCode = status;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail,
                Extensions = { ["code"] = code }
            }
        });
    }

    private static (int Status, string Title, string Code, string Detail) Map(Exception exception) =>
        exception switch
        {
            AuthenticationFailedException e =>
                (StatusCodes.Status401Unauthorized, "Nicht angemeldet", e.Code, e.Message),
            NotFoundException e =>
                (StatusCodes.Status404NotFound, "Nicht gefunden", e.Code, e.Message),
            ConflictException e =>
                (StatusCodes.Status409Conflict, "Konflikt", e.Code, e.Message),
            BusinessRuleException e =>
                (StatusCodes.Status422UnprocessableEntity, "Fachliche Regel verletzt", e.Code, e.Message),
            DbUpdateConcurrencyException =>
                (StatusCodes.Status409Conflict, "Konflikt", "concurrency_conflict",
                    "Der Datensatz wurde inzwischen geändert. Bitte neu laden."),
            // 2601 und 2627: Zwei gleichzeitige Anfragen wollten denselben eindeutigen Wert speichern.
            DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 } } =>
                (StatusCodes.Status409Conflict, "Konflikt", "duplicate_value",
                    "Dieser Eintrag existiert bereits. Bitte neu laden."),
            // Keine technischen Details nach außen geben, sie stehen nur im Log.
            _ => (StatusCodes.Status500InternalServerError, "Interner Fehler", "internal_error",
                "Es ist ein unerwarteter Fehler aufgetreten.")
        };
}
