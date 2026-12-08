using System.Security.Claims;
using Discussions.DAL;
using Discussions.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Discussions.Services;

namespace Discussions.Controllers;

[Authorize]
public class AccountController : Controller
{
    private readonly ITwoFactorRepository _twoFactorRepository;
    private readonly ITotpService _totp;

    public AccountController(ITwoFactorRepository twoFactorRepository, ITotpService totp)
    {
        _twoFactorRepository = twoFactorRepository;
        _totp = totp;
    }

    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    public async Task<IActionResult> TwoFactor()
    {
        if (CurrentUserId is null)
        {
            return Forbid();
        }

        var user = await _twoFactorRepository.FindById(CurrentUserId);

        if (user is null)
        {
            return Forbid();
        }

        return View(new TwoFactorStatusViewModel
        {
            Enabled = user.TotpEnabledAt is not null,
            EnabledAt = user.TotpEnabledAt,
            RecoveryCodesRemaining = await _twoFactorRepository.CountUnusedRecoveryCodes(CurrentUserId)
        });
    }

    [HttpGet]
    public async Task<IActionResult> EnableTwoFactor()
    {
        if (CurrentUserId is null)
        {
            return Forbid();
        }

        var user = await _twoFactorRepository.FindById(CurrentUserId);

        if (user is null)
        {
            return Forbid();
        }

        if (user.TotpEnabledAt is not null)
        {
            return RedirectToAction(nameof(TwoFactor));
        }

        return View(BuildEnrolment(user.Email, _totp.GenerateSecret()));
    }

    [HttpPost]
    public async Task<IActionResult> EnableTwoFactor(EnableTwoFactorViewModel form)
    {
        if (CurrentUserId is null)
        {
            return Forbid();
        }

        var user = await _twoFactorRepository.FindById(CurrentUserId);

        if (user is null)
        {
            return Forbid();
        }

        var secret = _totp.Unprotect(form.ProtectedSecret);

        if (secret is null)
        {
            ModelState.AddModelError(string.Empty, "That setup session expired. Scan the new code and try again.");
            return View(BuildEnrolment(user.Email, _totp.GenerateSecret()));
        }

        if (!ModelState.IsValid)
        {
            return View(BuildEnrolment(user.Email, secret));
        }

        if (!_totp.VerifyCode(secret, form.Code))
        {
            ModelState.AddModelError(nameof(form.Code), "That code isn't right. Check your app and try again.");
            return View(BuildEnrolment(user.Email, secret));
        }

        var codes = RecoveryCodeGenerator.Generate();

        var enabled = await _twoFactorRepository.EnableTotp(
            user.Id,
            _totp.Protect(secret),
            codes.Select(RecoveryCodeGenerator.Hash).ToList());

        if (!enabled)
        {
            ModelState.AddModelError(string.Empty, "Could not enable two-factor authentication. Please try again.");
            return View(BuildEnrolment(user.Email, secret));
        }

        TempData["RecoveryCodes"] = string.Join(',', codes);

        return RedirectToAction(nameof(RecoveryCodes));
    }

    public IActionResult RecoveryCodes()
    {
        var raw = TempData["RecoveryCodes"] as string;

        if (string.IsNullOrEmpty(raw))
        {
            return RedirectToAction(nameof(TwoFactor));
        }

        return View(raw.Split(','));
    }

    private EnableTwoFactorViewModel BuildEnrolment(string email, string secret)
    {
        var uri = _totp.BuildAuthenticatorUri(email, secret);
        var png = _totp.BuildQrCodePng(uri);

        return new EnableTwoFactorViewModel
        {
            ProtectedSecret = _totp.Protect(secret),
            ManualKey = secret,
            QrCodeDataUri = $"data:image/png;base64,{Convert.ToBase64String(png)}",
        };
    }

}
