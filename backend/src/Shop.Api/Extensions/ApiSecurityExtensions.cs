using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpOverrides;

namespace Shop.Api.Extensions;

public static class ApiSecurityExtensions
{
    public const string AuthRateLimit = "auth";
    public const string BookingRateLimit = "booking";

    public static IServiceCollection AddApiSecurity(this IServiceCollection services)
    {
        // Jeder Endpunkt verlangt eine Anmeldung, außer er ist mit AllowAnonymous freigegeben.
        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        // Anfragen kommen später über den SvelteKit-Server, die echte IP steht dann im Header.
        services.Configure<ForwardedHeadersOptions>(options =>
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto);

        // Anmeldungen und Terminbuchungen zählen getrennt.
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(AuthRateLimit, TenPerMinute);
            options.AddPolicy(BookingRateLimit, TenPerMinute);
        });

        return services;
    }

    /// <summary>Höchstens 10 Anfragen je Minute und IP-Adresse.</summary>
    private static RateLimitPartition<string> TenPerMinute(HttpContext context) =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unbekannt",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1)
            });

    public static long GetUserId(this ClaimsPrincipal user) =>
        long.TryParse(user.FindFirstValue("sub"), out var id)
            ? id
            : throw new InvalidOperationException("Das Token enthält keine gültige Benutzer-ID.");
}
