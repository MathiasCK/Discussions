using System.Security.Claims;
using Discussions.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Discussions.Extensions;

public static class HttpContextExtensions
{
    public const string TwoFactorScheme = "Discussions.TwoFactor";

    public static async Task SignInUserAsync(this HttpContext httpContext, User user)
    {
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

    public static Task SignInPartialAsync(this HttpContext httpContext, User user)
    {
        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, user.Id)],
            TwoFactorScheme);

        return httpContext.SignInAsync(TwoFactorScheme, new ClaimsPrincipal(identity));
    }

    public static async Task<string?> GetPendingTwoFactorUserIdAsync(this HttpContext httpContext)
    {
        var result = await httpContext.AuthenticateAsync(TwoFactorScheme);

        return result.Succeeded
            ? result.Principal?.FindFirstValue(ClaimTypes.NameIdentifier)
            : null;
    }

}
