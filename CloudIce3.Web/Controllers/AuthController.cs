using System.Security.Claims;
using CloudIce3.Web.Models;
using CloudIce3.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace CloudIce3.Web.Controllers;

public class AuthController : Controller
{
    private readonly IUserStore _store;
    public AuthController(IUserStore store) { _store = store; }

    [HttpGet] public IActionResult Register() => View(new RegisterRequest());

    [HttpPost][ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterRequest model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = new User
        {
            Username = model.Username.Trim().ToLowerInvariant(),
            Email = model.Email.Trim(),
            DisplayName = string.IsNullOrWhiteSpace(model.DisplayName) ? model.Username : model.DisplayName!.Trim()
        };

        if (!_store.TryCreate(user, model.Password, out var err))
        {
            ModelState.AddModelError("", err ?? "Registration failed.");
            return View(model);
        }

        await SignIn(user);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet] public IActionResult Login() => View(new LoginRequest());

    [HttpPost][ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginRequest model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = _store.GetByUsernameOrEmail(model.UsernameOrEmail.Trim());
        if (user is null || !_store.VerifyPassword(user, model.Password))
        {
            ModelState.AddModelError("", "Invalid credentials.");
            return View(model);
        }

        await SignIn(user);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost][ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    private async Task SignIn(User user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Email, user.Email)
        };
        var id = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(id));
    }
}
