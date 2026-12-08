using System.Security.Claims;
using Discussions.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Discussions.Extensions;

public static class HttpContextExtensions
{
    public const string TwoFactorScheme = "Discussions.TwoFactor";
    public const string TwoFactorAttemptsClaim = "2fa_attempts";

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

    public static Task SignInPartialAsync(this HttpContext httpContext, User user, int attempts = 0)
    {
        var identity = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(TwoFactorAttemptsClaim, attempts.ToString()),
        ],
            TwoFactorScheme);

        return httpContext.SignInAsync(TwoFactorScheme, new ClaimsPrincipal(identity));
    }

    public static Task SignOutPartialAsync(this HttpContext httpContext)
    {
        return httpContext.SignOutAsync(TwoFactorScheme);
    }


    public static async Task<string?> GetPendingTwoFactorUserIdAsync(this HttpContext httpContext)
    {
        var result = await httpContext.AuthenticateAsync(TwoFactorScheme);

        return result.Succeeded
            ? result.Principal?.FindFirstValue(ClaimTypes.NameIdentifier)
            : null;
    }

    public static async Task<PendingTwoFactor?> GetPendingTwoFactorAsync(this HttpContext httpContext)
    {
        var result = await httpContext.AuthenticateAsync(TwoFactorScheme);

        if (!result.Succeeded || result.Principal is null)
        {
            return null;
        }

        var userId = result.Principal.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId is null)
        {
            return null;
        }

        _ = int.TryParse(result.Principal.FindFirstValue(TwoFactorAttemptsClaim), out var attempts);

        return new PendingTwoFactor(userId, attempts);

    }

    public sealed record PendingTwoFactor(string UserId, int Attempts);

}
