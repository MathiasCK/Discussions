using Discussions.DAL;
using Discussions.Extensions;
using Discussions.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Discussions.Controllers;

public class SignupController : Controller
{
    private readonly ISignupRepository _signupRepository;

    public SignupController(ISignupRepository signupRepository)
    {
        _signupRepository = signupRepository;
    }

    public IActionResult Index()
    {
        return View(new SignupViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Index(SignupViewModel form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        if (await _signupRepository.EmailExists(form.Email))
        {
            ModelState.AddModelError(nameof(form.Email), "That email is already registered.");
            return View(form);
        }

        var user = await _signupRepository.CreateUser(form.Email, form.Password);

        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Something went wrong creating your account. Please try again.");
            return View(form);
        }

        await HttpContext.SignInUserAsync(user);

        return RedirectToAction("Index", "Home");
    }
}
