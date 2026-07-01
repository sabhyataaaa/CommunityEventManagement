using CommunityEventManagement.Business.DTOs;
using CommunityEventManagement.Business.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace CommunityEventManagement.Web.Auth;

/// <summary>
/// MVC controller that handles cookie sign-in/sign-out endpoints.
/// Blazor Server can't directly sign in via HttpContext on interactive requests,
/// so we use a traditional POST → redirect flow.
///
/// Redirect logic after successful login:
///   • Admin role  → /admin/dashboard (unless a specific returnUrl is provided)
///   • All others  → returnUrl (defaults to /)
/// </summary>
[Route("[controller]")]
public class AccountController : Controller
{
    private readonly IParticipantService _participantService;

    public AccountController(IParticipantService participantService)
    {
        _participantService = participantService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromForm] string email,
        [FromForm] string password,
        [FromForm] string returnUrl = "/")
    {
        var dto = new LoginDto { Email = email, Password = password };
        var participant = await _participantService.AuthenticateAsync(dto);

        if (participant == null)
        {
            return Redirect("/login?error=1");
        }

        var principal = CustomAuthStateProvider.BuildPrincipal(participant);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        // Admins always land on the admin dashboard unless a specific returnUrl was given
        if (participant.Role == "Admin" &&
            (string.IsNullOrEmpty(returnUrl) || returnUrl == "/"))
        {
            return Redirect("/admin/dashboard");
        }

        return LocalRedirect(string.IsNullOrEmpty(returnUrl) ? "/" : returnUrl);
    }

    [HttpGet("logout")]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Redirect("/");
    }
}
