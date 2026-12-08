using System.Security.Claims;
using Discussions.DAL;
using Discussions.Models;
using Discussions.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace Discussions.Controllers;

[Authorize]
public class DiscussionsController : Controller
{
    private readonly IDiscussionsRepository _discussionsRepository;

    public DiscussionsController(IDiscussionsRepository discussionsRepository)
    {
        _discussionsRepository = discussionsRepository;
    }

    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    public async Task<IActionResult> Index()
    {
        var discussions = await _discussionsRepository.FetchDiscussions();

        if (discussions is null)
        {
            TempData["ErrorMessage"] = "Discussions could not be fetched";
            return RedirectToAction("Index", "Home");
        }

        return View(discussions);
    }

    public async Task<IActionResult> Details(string id)
    {
        var discussion = await _discussionsRepository.FetchDiscussion(id);

        if (discussion is null)
        {
            TempData["ErrorMessage"] = "Discussion could not be fetched";
            return RedirectToAction(nameof(Index));
        }

        return View(discussion);
    }

    public IActionResult Create()
    {
        return View(new DiscussionFormViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(DiscussionFormViewModel form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        var userEmail = User.Identity?.Name;

        if (userEmail is null)
        {
            return Forbid();
        }

        var discussion = new Discussion
        {
            Id = Guid.NewGuid().ToString(),
            Topic = form.Topic,
            Body = form.Body,
            Created = DateTime.Now,
            Updated = DateTime.Now,
        };

        var created = await _discussionsRepository.CreateDiscussion(discussion, userEmail);

        if (!created)
        {
            ModelState.AddModelError(string.Empty, "Discussion could not be created. Please try again.");
            return View(form);
        }

        TempData["SuccessMessage"] = "Discussion created";
        return RedirectToAction(nameof(Details), new { id = discussion.Id });
    }
    public async Task<IActionResult> Update(string id)
    {
        var discussion = await _discussionsRepository.FetchDiscussion(id);

        if (discussion is null)
        {
            TempData["ErrorMessage"] = "Discussion could not be fetched";
            return RedirectToAction(nameof(Index));
        }

        if (discussion.Author?.Id != CurrentUserId)
        {
            return Forbid();
        }

        return View(new DiscussionFormViewModel
        {
            Id = discussion.Id,
            Topic = discussion.Topic,
            Body = discussion.Body,
        });
    }

    [HttpPost]
    public async Task<IActionResult> UpdateConfirmed(DiscussionFormViewModel form)
    {
        if (form.Id is null)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(nameof(Update), form);
        }

        var discussion = await _discussionsRepository.FetchDiscussion(form.Id);

        if (discussion is null)
        {
            TempData["ErrorMessage"] = "Discussion could not be fetched";
            return RedirectToAction(nameof(Index));
        }

        if (discussion.Author?.Id != CurrentUserId)
        {
            return Forbid();
        }

        var updated = await _discussionsRepository.Update(form.Id, form.Topic, form.Body);

        if (!updated)
        {
            ModelState.AddModelError(string.Empty, "Discussion could not be updated. Please try again.");
            return View(nameof(Update), form);
        }

        TempData["SuccessMessage"] = "Discussion updated";
        return RedirectToAction(nameof(Details), new { id = form.Id });
    }

    public async Task<IActionResult> Delete(string id)
    {
        var discussion = await _discussionsRepository.FetchDiscussion(id);

        if (discussion is null)
        {
            TempData["ErrorMessage"] = "Discussion could not be fetched";
            return RedirectToAction(nameof(Index));
        }

        if (discussion.Author?.Id != CurrentUserId)
        {
            return Forbid();
        }

        return View(discussion);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var discussion = await _discussionsRepository.FetchDiscussion(id);

        if (discussion is null || discussion.Author?.Id != CurrentUserId)
        {
            return Forbid();
        }

        var deleted = await _discussionsRepository.DeleteDiscussion(id);

        if (!deleted)
        {
            TempData["ErrorMessage"] = "Discussion could not be deleted";
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Discussion deleted";
        return RedirectToAction(nameof(Index));
    }

}

