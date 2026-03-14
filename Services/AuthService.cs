using HS.Models;

namespace HS.Services;

public class AuthService : IAuthService
{
    private readonly List<AppUser> _users = new();
    private AppUser? _currentUser;

    public bool IsLoggedIn => _currentUser != null;
    public string? CurrentUserId => _currentUser?.Id;

    public bool TryGetUserId(out string? userId)
    {
        userId = _currentUser?.Id;
        return _currentUser != null;
    }

    public Task<(bool success, string? error)> LoginAsync(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return Task.FromResult<(bool, string?)>((false, "请输入邮箱和密码"));

        if (_users.Count > 0)
        {
            var user = _users.FirstOrDefault(u =>
                u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
                u.PasswordHash == password);
            if (user == null)
                return Task.FromResult<(bool, string?)>((false, "邮箱或密码错误"));
            _currentUser = user;
        }
        else
        {
            _currentUser = new AppUser { Email = email, CreatedAt = DateTime.UtcNow };
        }

        return Task.FromResult<(bool, string?)>((true, null));
    }

    public Task<(bool success, string? error)> RegisterAsync(string email, string password)
    {
        if (_users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            return Task.FromResult<(bool, string?)>((false, "该邮箱已注册"));

        var user = new AppUser
        {
            Email = email,
            PasswordHash = password,
            CreatedAt = DateTime.UtcNow
        };
        _users.Add(user);
        return Task.FromResult<(bool, string?)>((true, null));
    }

    public void Logout()
    {
        _currentUser = null;
    }
}
