using System.ComponentModel.DataAnnotations;

namespace CloudIce3.Web.Models;

public class RegisterRequest
{
    [Required, MinLength(3)]
    public string Username { get; set; } = "";
    [Required, EmailAddress]
    public string Email { get; set; } = "";
    [Required, MinLength(6)]
    public string Password { get; set; } = "";
    public string? DisplayName { get; set; }
}

public class LoginRequest
{
    [Required]
    public string UsernameOrEmail { get; set; } = "";
    [Required]
    public string Password { get; set; } = "";
}
