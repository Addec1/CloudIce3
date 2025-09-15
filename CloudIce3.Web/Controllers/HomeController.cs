using CloudIce3.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloudIce3.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    public IActionResult Index()
    {
        var me = User.Identity?.Name ?? "unknown";
        var model = new ProfileGetResponse
        {
            Username = me,
            DisplayName = me,
            Email = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Email)?.Value ?? ""
        };
        return View(model);
    }
}

public class ProfileGetResponse
{
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string DisplayName { get; set; } = "";
}
