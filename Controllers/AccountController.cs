using System.Security.Claims;
using Discussions.DAL;
using Discussions.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Discussions.Controllers;

[Authorize]
public class AccountController : Controller
{
    private readonly ITwoFactorRepository _twoFactorRepository;

    public AccountController(ITwoFactorRepository twoFactorRepository)
    {
        _twoFactorRepository = twoFactorRepository;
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

}
