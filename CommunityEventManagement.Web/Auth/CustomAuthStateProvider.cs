using CommunityEventManagement.Business.DTOs;
using CommunityEventManagement.Business.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace CommunityEventManagement.Web.Auth;

/// <summary>
/// Custom AuthenticationStateProvider that reads the authenticated user from
/// the ASP.NET Core cookie and exposes a ClaimsPrincipal to Blazor components.
/// Uses simple cookie-based session — no external identity providers.
/// </summary>
public class CustomAuthStateProvider : AuthenticationStateProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CustomAuthStateProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var user = _httpContextAccessor.HttpContext?.User
                   ?? new ClaimsPrincipal(new ClaimsIdentity());
        return Task.FromResult(new AuthenticationState(user));
    }

    /// <summary>Builds the cookie claims principal and signs in the user.</summary>
    public static ClaimsPrincipal BuildPrincipal(ParticipantDetailDto participant)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, participant.ParticipantId.ToString()),
            new(ClaimTypes.Name, participant.FullName),
            new(ClaimTypes.Email, participant.Email),
            new(ClaimTypes.Role, participant.Role),
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return new ClaimsPrincipal(identity);
    }
}
