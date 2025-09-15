using System.Collections.Concurrent;
using CloudIce3.Web.Models;

namespace CloudIce3.Web.Services;

public class InMemoryUserStore : IUserStore
{
    private readonly ConcurrentDictionary<string, User> _users = new(StringComparer.OrdinalIgnoreCase);

    public bool TryCreate(User user, string password, out string? error)
    {
        error = null;

        if (_users.ContainsKey(user.Username))
        {
            error = "Username already exists.";
            return false;
        }
        if (_users.Values.Any(u => string.Equals(u.Email, user.Email, StringComparison.OrdinalIgnoreCase)))
        {
            error = "Email already registered.";
            return false;
        }

        user.PasswordHash = PasswordHasher.Hash(password);
        _users[user.Username] = user;
        return true;
    }

    public User? GetByUsernameOrEmail(string input)
    {
        if (_users.TryGetValue(input, out var u)) return u;
        return _users.Values.FirstOrDefault(u => string.Equals(u.Email, input, StringComparison.OrdinalIgnoreCase));
    }

    public bool VerifyPassword(User user, string password) => PasswordHasher.Verify(password, user.PasswordHash);

    public bool UpdateProfile(string username, string displayName, string email)
    {
        if (!_users.TryGetValue(username, out var u)) return false;
        u.DisplayName = displayName;
        u.Email = email;
        _users[username] = u;
        return true;
    }

    // Seed an example account for convenience
    public InMemoryUserStore()
    {
        var demo = new User
        {
            Username = "demo",
            Email = "demo@example.com",
            DisplayName = "Demo User"
        };
        demo.PasswordHash = PasswordHasher.Hash("Password123!");
        _users[demo.Username] = demo;
    }
}
