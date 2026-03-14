namespace HS.Services;

public interface IAuthService
{
    bool IsLoggedIn { get; }
    string? CurrentUserId { get; }
    bool TryGetUserId(out string? userId);
    Task<(bool success, string? error)> LoginAsync(string email, string password);
    Task<(bool success, string? error)> RegisterAsync(string email, string password);
    void Logout();
}
