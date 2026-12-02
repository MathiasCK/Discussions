using Discussions.Models;
using Microsoft.EntityFrameworkCore;

namespace Discussions.DAL
{
    public class CommentsRepository : ICommentsRepository
    {
        private readonly DB _db;
        private readonly ILogger<CommentsRepository> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CommentsRepository(IHttpContextAccessor httpContextAccessor, DB db, ILogger<CommentsRepository> logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _db = db;
            _logger = logger;
        }

        public async Task<bool> CreateComment(Comment comment)
        {
            try
            {
                var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");

                var existingUser = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);

                if (existingUser == null)
                {
                    _logger.LogWarning("Could not set comment author: no user with id {UserId}", userId);
                    return false;
                }

                comment.Author = existingUser;

                _db.Comments.Add(comment);
                await _db.SaveChangesAsync();
                _logger.LogInformation("Created comment {CommentId}", comment.Id);
                return true;
            }
            catch (Exception e)
             {
                _logger.LogError(e, "Could not create comment {CommentId}", comment.Id);
                return false;
            }

        }

        private async Task<Comment?> FetchComment(string id)
        {
            try
            {
                return await _db.Comments.FirstOrDefaultAsync(i => i.Id == id);
            }
            catch (Exception e)
 {
                _logger.LogError(e, "Could not fetch comment {CommentId}", id);
                return null;
            }

        }

        public async Task<bool> DeleteComment(string id)
        {
            try
            {
                var comment = await FetchComment(id);

                if (comment == null)
                {
                    return false;
                }

                _db.Comments.Remove(comment);
                await _db.SaveChangesAsync();
                _logger.LogInformation("Deleted comment {CommentId}", id);
                return true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Could not delete comment {CommentId}", id);
                return false;
            }

        }
    }
}

