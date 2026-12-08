using Discussions.DAL;
using Discussions.Extensions;
using Discussions.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Discussions.Services;
using Microsoft.AspNetCore.Authentication;
using Discussions.Models;
using static Discussions.Extensions.HttpContextExtensions;

namespace Discussions.Controllers;

public class LoginController : Controller
{

    private readonly ILoginRepository _loginRepository;
    private readonly ITwoFactorRepository _twoFactorRepository;
    private readonly ITotpService _totp;
    private const int MaxTwoFactorAttempts = 5;


    public LoginController(
        ILoginRepository loginRepository,
        ITwoFactorRepository twoFactorRepository,
        ITotpService totp)
    {
        _loginRepository = loginRepository;
        _twoFactorRepository = twoFactorRepository;
        _totp = totp;
    }

    public IActionResult Index(string? returnUrl)
    {
        ViewBag.ErrorMessage = TempData["ErrorMessage"]?.ToString();
        ViewBag.SuccessMessage = TempData["SuccessMessage"]?.ToString();

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    public async Task<IActionResult> Index(LoginViewModel form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        var user = await _loginRepository.FindByCredentials(form.Email, form.Password);

        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Incorrect email or password.");
            return View(form);
        }

        if (user.TotpEnabledAt is not null)
        {
            await HttpContext.SignInPartialAsync(user);

            return RedirectToAction(nameof(TwoFactor), new { returnUrl = form.ReturnUrl });
        }

        await HttpContext.SignInUserAsync(user);

        return RedirectToLocal(form.ReturnUrl);
    }

    [HttpGet]
    public async Task<IActionResult> TwoFactor(string? returnUrl)
    {
        if (await HttpContext.GetPendingTwoFactorAsync() is null)
        {
            return RedirectToAction(nameof(Index));
        }

        return View(new TwoFactorLoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    public async Task<IActionResult> TwoFactor(TwoFactorLoginViewModel form)
    {
        var pending = await HttpContext.GetPendingTwoFactorAsync();

        if (pending is null)
        {
            return RedirectToAction(nameof(Index));
        }

        if (!ModelState.IsValid)
        {
            return View(form);
        }

        var user = await _twoFactorRepository.FindById(pending.UserId);
        var secret = user?.TotpSecret is null ? null : _totp.Unprotect(user.TotpSecret);

        if (user is not null && secret is not null && _totp.VerifyCode(secret, form.Code))
        {
            await HttpContext.SignOutPartialAsync();
            await HttpContext.SignInUserAsync(user);

            return RedirectToLocal(form.ReturnUrl);
        }

        var remaining = await RegisterFailedAttempt(user, pending);

        if (remaining is null)
        {
            TempData["ErrorMessage"] = "Too many incorrect codes. Please sign in again.";
            return RedirectToAction(nameof(Index));
        }

        ModelState.AddModelError(nameof(form.Code), $"That code isn't right. {remaining} attempts left.");
        return View(form);
    }

    [HttpGet]
    public async Task<IActionResult> UseRecoveryCode(string? returnUrl)
    {
        if (await HttpContext.GetPendingTwoFactorAsync() is null)
        {
            return RedirectToAction(nameof(Index));
        }

        return View(new RecoveryCodeLoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    public async Task<IActionResult> UseRecoveryCode(RecoveryCodeLoginViewModel form)
    {
        var pending = await HttpContext.GetPendingTwoFactorAsync();

        if (pending is null)
        {
            return RedirectToAction(nameof(Index));
        }

        if (!ModelState.IsValid)
        {
            return View(form);
        }

        var user = await _twoFactorRepository.FindById(pending.UserId);

        var consumed = user is not null && await _twoFactorRepository.ConsumeRecoveryCode(
            user.Id,
            RecoveryCodeGenerator.Hash(form.Code));

        if (consumed)
        {
            await HttpContext.SignOutPartialAsync();
            await HttpContext.SignInUserAsync(user!);

            TempData["SuccessMessage"] = "Signed in with a recovery code. That code can't be used again.";
            return RedirectToLocal(form.ReturnUrl);
        }

        var remaining = await RegisterFailedAttempt(user, pending);

        if (remaining is null)
        {
            TempData["ErrorMessage"] = "Too many incorrect codes. Please sign in again.";
            return RedirectToAction(nameof(Index));
        }

        ModelState.AddModelError(nameof(form.Code), $"That code isn't valid. {remaining} attempts left.");
        return View(form);
    }


    private async Task<int?> RegisterFailedAttempt(User? user, PendingTwoFactor pending)
    {
        var remaining = MaxTwoFactorAttempts - (pending.Attempts + 1);

        if (user is null || remaining <= 0)
        {
            await HttpContext.SignOutPartialAsync();
            return null;
        }

        await HttpContext.SignInPartialAsync(user, pending.Attempts + 1);

        return remaining;
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        return Url.IsLocalUrl(returnUrl)
            ? Redirect(returnUrl)
            : RedirectToAction("Index", "Home");
    }

}

