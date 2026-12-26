namespace Shop.Application.Identity;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    Task<AuthResponse> RefreshAsync(string refreshToken, CancellationToken cancellationToken);
    Task LogoutAsync(string refreshToken, CancellationToken cancellationToken);

    /// <summary>Beendet alle Sitzungen und liefert Tokens für eine neue.</summary>
    Task<AuthResponse> ChangePasswordAsync(
        long userId, ChangePasswordRequest request, CancellationToken cancellationToken);
}
