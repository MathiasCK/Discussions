using Discussions.DAL;
using Discussions.Models;
using Microsoft.AspNetCore.Mvc;

namespace Discussions.Controllers
{
    [ServiceFilter(typeof(UserSessionFiler))]
    public class CommentsController : Controller
    {
        private readonly ICommentsRepository _commentsRepository;

        public CommentsController(ICommentsRepository commentsRepository)
        {
            _commentsRepository = commentsRepository;
        }

        [HttpPost]
        public async Task<IActionResult> CreateComment(string comment, string discussionId)
        {
            var newComment = new Comment
            {
                Id = Guid.NewGuid().ToString(),
                DiscussionId = discussionId,
                Text = comment,
                Created = DateTime.Now,
            };

            var created = await _commentsRepository.CreateComment(newComment);

            if (Request.Headers.ContainsKey("HX-Request"))
            {
                if (!created)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError);
                }

                return PartialView("_Comment", newComment);
            }

            if (!created)
            {
                TempData["ErrorMessage"] = "Comment could not be created";
                return RedirectToAction("Details", "Discussions", new { id = discussionId });
            }

            TempData["SuccessMessage"] = "Comment created";
            return RedirectToAction("Details", "Discussions", new { id = discussionId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteComment(string id, string discussionId)
        {
            var deleted = await _commentsRepository.DeleteComment(id);

            if (Request.Headers.ContainsKey("HX-Request"))
            {
                if (!deleted)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError);
                }

                return new EmptyResult();
            }

            if (!deleted)
            {
                TempData["ErrorMessage"] = "Could not delete comment";
                return RedirectToAction("Details", "Discussions", new { id = discussionId });
            }

            TempData["SuccessMessage"] = "Comment deleted";
            return RedirectToAction("Details", "Discussions", new { id = discussionId });
        }

    }
}

