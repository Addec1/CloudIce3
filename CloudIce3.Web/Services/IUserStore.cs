using CloudIce3.Web.Models;

namespace CloudIce3.Web.Services;

public interface IUserStore
{
    bool TryCreate(User user, string password, out string? error);
    User? GetByUsernameOrEmail(string input);
    bool VerifyPassword(User user, string password);
    bool UpdateProfile(string username, string displayName, string email);
}
