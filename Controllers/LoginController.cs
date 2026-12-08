using Discussions.DAL;
using Discussions.Extensions;
using Discussions.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Discussions.Services;
using Microsoft.AspNetCore.Authentication;

namespace Discussions.Controllers;

public class LoginController : Controller
{

    private readonly ILoginRepository _loginRepository;
    private readonly ITwoFactorRepository _twoFactorRepository;
    private readonly ITotpService _totp;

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
        if (await HttpContext.GetPendingTwoFactorUserIdAsync() is null)
        {
            return RedirectToAction(nameof(Index));
        }

        return View(new TwoFactorLoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    public async Task<IActionResult> TwoFactor(TwoFactorLoginViewModel form)
    {
        var userId = await HttpContext.GetPendingTwoFactorUserIdAsync();

        if (userId is null)
        {
            return RedirectToAction(nameof(Index));
        }

        if (!ModelState.IsValid)
        {
            return View(form);
        }

        var user = await _twoFactorRepository.FindById(userId);
        var secret = user?.TotpSecret is null ? null : _totp.Unprotect(user.TotpSecret);

        if (user is null || secret is null || !_totp.VerifyCode(secret, form.Code))
        {
            ModelState.AddModelError(nameof(form.Code), "That code isn't right. Try again.");
            return View(form);
        }

        await HttpContext.SignOutAsync(HttpContextExtensions.TwoFactorScheme);
        await HttpContext.SignInUserAsync(user);

        return RedirectToLocal(form.ReturnUrl);
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        return Url.IsLocalUrl(returnUrl)
            ? Redirect(returnUrl)
            : RedirectToAction("Index", "Home");
    }

}

