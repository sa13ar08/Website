using System.Linq.Expressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shop.Application.Common.Exceptions;
using Shop.Application.Identity;
using Shop.Domain.Customers;
using Shop.Domain.Identity;
using Shop.Infrastructure.Persistence;

namespace Shop.Infrastructure.Identity;

public sealed class AuthService(
    UserManager<ApplicationUser> userManager,
    ShopDbContext dbContext,
    TokenFactory tokenFactory,
    TimeProvider timeProvider,
    ILogger<AuthService> logger) : IAuthService
{
    // Wird geprüft, wenn es das Konto nicht gibt. So dauert die Antwort gleich lang
    // und verrät nicht, ob eine E-Mail-Adresse registriert ist.
    private static readonly string DummyHash =
        new PasswordHasher<ApplicationUser>().HashPassword(new ApplicationUser(), Guid.NewGuid().ToString());

    private DateTime Now => timeProvider.GetUtcNow().UtcDateTime;

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();
        var user = new ApplicationUser { UserName = email, Email = email, CreatedAt = Now };

        // Konto, Rolle und Profil entstehen gemeinsam oder gar nicht.
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        EnsureSucceeded(await userManager.CreateAsync(user, request.Password));
        EnsureSucceeded(await userManager.AddToRoleAsync(user, Roles.Customer));

        dbContext.CustomerProfiles.Add(new CustomerProfile
        {
            UserId = user.Id,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim()
        });

        var response = await IssueTokensAsync(user, Guid.NewGuid(), cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return response;
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email.Trim());

        if (user is null)
        {
            userManager.PasswordHasher.VerifyHashedPassword(new ApplicationUser(), DummyHash, request.Password);
            throw InvalidCredentials();
        }

        if (await userManager.IsLockedOutAsync(user))
        {
            throw InvalidCredentials();
        }

        if (!await userManager.CheckPasswordAsync(user, request.Password))
        {
            await userManager.AccessFailedAsync(user);
            throw InvalidCredentials();
        }

        await userManager.ResetAccessFailedCountAsync(user);

        return await IssueTokensAsync(user, Guid.NewGuid(), cancellationToken);
    }

    public async Task<AuthResponse> RefreshAsync(string refreshToken, CancellationToken cancellationToken)
    {
        var stored = await FindTokenAsync(refreshToken, cancellationToken);
        var result = stored?.Use(Now) ?? RefreshTokenUse.Rejected;

        if (stored is null || result == RefreshTokenUse.Rejected)
        {
            throw InvalidSession();
        }

        if (result == RefreshTokenUse.Reused)
        {
            logger.LogWarning(
                "Refresh-Token von Benutzer {UserId} wurde erneut verwendet, Sitzung wird beendet", stored.UserId);
            await RevokeSessionAsync(stored.SessionId, cancellationToken);
            throw InvalidSession();
        }

        var user = await userManager.FindByIdAsync(stored.UserId.ToString());

        if (user is null || await userManager.IsLockedOutAsync(user))
        {
            throw InvalidSession();
        }

        return await IssueTokensAsync(user, stored.SessionId, cancellationToken);
    }

    public async Task LogoutAsync(string refreshToken, CancellationToken cancellationToken)
    {
        // Ein unbekanntes Token ist kein Fehler: Der Benutzer ist dann bereits abgemeldet.
        if (await FindTokenAsync(refreshToken, cancellationToken) is { } stored)
        {
            await RevokeSessionAsync(stored.SessionId, cancellationToken);
        }
    }

    public async Task<AuthResponse> ChangePasswordAsync(
        long userId, ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        // Ein noch gültiges JWT kann zu einem inzwischen gelöschten Konto gehören.
        var user = await userManager.FindByIdAsync(userId.ToString()) ?? throw InvalidSession();

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        EnsureSucceeded(await userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword));

        // Falls jemand das alte Passwort kannte, fliegt er jetzt überall raus.
        await RevokeAsync(t => t.UserId == userId, cancellationToken);

        var response = await IssueTokensAsync(user, Guid.NewGuid(), cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return response;
    }

    private Task<RefreshToken?> FindTokenAsync(string refreshToken, CancellationToken cancellationToken)
    {
        var hash = TokenFactory.Hash(refreshToken);
        return dbContext.RefreshTokens.SingleOrDefaultAsync(t => t.TokenHash == hash, cancellationToken);
    }

    private async Task<AuthResponse> IssueTokensAsync(
        ApplicationUser user, Guid sessionId, CancellationToken cancellationToken)
    {
        var now = Now;
        var roles = await userManager.GetRolesAsync(user);
        var access = tokenFactory.CreateAccessToken(user, roles, now);
        var refresh = tokenFactory.CreateRefreshToken(now);

        dbContext.RefreshTokens.Add(new RefreshToken(
            user.Id, sessionId, TokenFactory.Hash(refresh.Token), now, refresh.ExpiresAt));
        await dbContext.SaveChangesAsync(cancellationToken);

        return new AuthResponse(access.Token, access.ExpiresAt, refresh.Token, refresh.ExpiresAt);
    }

    private Task RevokeSessionAsync(Guid sessionId, CancellationToken cancellationToken) =>
        RevokeAsync(t => t.SessionId == sessionId, cancellationToken);

    private Task RevokeAsync(Expression<Func<RefreshToken, bool>> filter, CancellationToken cancellationToken)
    {
        DateTime? now = Now;
        return dbContext.RefreshTokens
            .Where(filter)
            .Where(t => t.RevokedAt == null)
            .ExecuteUpdateAsync(update => update.SetProperty(t => t.RevokedAt, now), cancellationToken);
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (result.Succeeded)
        {
            return;
        }

        if (result.Errors.Any(e => e.Code is "DuplicateUserName" or "DuplicateEmail"))
        {
            throw new ConflictException("email_taken", "Zu dieser E-Mail-Adresse gibt es bereits ein Konto.");
        }

        if (result.Errors.Any(e => e.Code == "PasswordMismatch"))
        {
            throw new BusinessRuleException("current_password_wrong", "Das aktuelle Passwort ist falsch.");
        }

        throw new BusinessRuleException(
            "account_invalid", string.Join(" ", result.Errors.Select(e => e.Description)));
    }

    private static AuthenticationFailedException InvalidCredentials() => new(
        "invalid_credentials",
        "E-Mail oder Passwort ist falsch. Nach mehreren Fehlversuchen ist das Konto für 15 Minuten gesperrt.");

    private static AuthenticationFailedException InvalidSession() => new(
        "invalid_session", "Die Sitzung ist abgelaufen. Bitte neu anmelden.");
}
