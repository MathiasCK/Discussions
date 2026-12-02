using System.Security.Claims;
using Discussions.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Discussions.Extensions;

public static class HttpContextExtensions
{
    public static async Task SignInUserAsync(this HttpContext httpContext, User user)
    {
        httpContext.Session.SetString("UserId", user.Id);
        httpContext.Session.SetString("UserEmail", user.Email);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.Email),
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await httpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));
    }
}
