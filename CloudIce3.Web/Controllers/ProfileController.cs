using CloudIce3.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloudIce3.Web.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly IUserStore _store;
    public ProfileController(IUserStore store) { _store = store; }

    [HttpGet]
    public IActionResult Edit()
    {
        var me = User.Identity?.Name ?? "";
        var email = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Email)?.Value ?? "";
        ViewData["DisplayName"] = me;
        ViewData["Email"] = email;
        return View();
    }

    [HttpPost][ValidateAntiForgeryToken]
    public IActionResult Edit(string displayName, string email)
    {
        var me = User.Identity?.Name ?? "";
        if (string.IsNullOrWhiteSpace(me)) return RedirectToAction("Login", "Auth");

        if (!_store.UpdateProfile(me, displayName, email))
        {
            TempData["Error"] = "Update failed.";
        }
        else
        {
            TempData["Ok"] = "Profile updated.";
        }
        return RedirectToAction("Index", "Home");
    }
}
