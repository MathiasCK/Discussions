using Discussions.DAL;
using Discussions.Extensions;
using Discussions.ViewModels;
using Microsoft.AspNetCore.Mvc;


namespace Discussions.Controllers;

public class LoginController : Controller
{

    private readonly ILoginRepository _loginRepository;

    public LoginController(ILoginRepository loginRepository)
    {
        _loginRepository = loginRepository;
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

        await HttpContext.SignInUserAsync(user);

        if (Url.IsLocalUrl(form.ReturnUrl))
        {
            return Redirect(form.ReturnUrl);
        }

        return RedirectToAction("Index", "Home");
    }
}

