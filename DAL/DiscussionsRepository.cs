using Discussions.Models;
using Microsoft.EntityFrameworkCore;

namespace Discussions.DAL;

public class DiscussionsRepository : IDiscussionsRepository
{
    private readonly DB _db;
    private readonly ILogger<DiscussionsRepository> _logger;

    public DiscussionsRepository(DB db, ILogger<DiscussionsRepository> logger)
    {
        _db = db;
        _logger = logger;
    }


    public async Task<IEnumerable<Discussion>?> FetchDiscussions()
    {
        try
        {
            return await _db.Discussions
                .Include(d => d.Author)
                .Include(d => d.Comments)
                .ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Could not fetch discussions");
            return null;
        }
    }

    public async Task<Discussion?> FetchDiscussion(string id)
    {
        try
        {
            return await _db.Discussions
                .Include(d => d.Author)
                .Include(d => d.Comments)
                .ThenInclude(c => c.Author)
                .FirstOrDefaultAsync(i => i.Id == id);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Could not fetch discussion {DiscussionId}", id);
            return null;
        }
    }

    public async Task<bool> CreateDiscussion(Discussion discussion, string authorEmail)
    {
        try
        {
            var author = await _db.Users.FirstOrDefaultAsync(u => u.Email == authorEmail);

            if (author is null)
            {
                _logger.LogWarning("Could not create discussion: no user with email {Email}", authorEmail);
                return false;
            }

            discussion.Author = author;

            _db.Discussions.Add(discussion);
            await _db.SaveChangesAsync();
            _logger.LogInformation("Created discussion {DiscussionId}", discussion.Id);
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Could not create discussion for {Email}", authorEmail);
            return false;
        }
    }

    public async Task<bool> Update(string id, string topic, string body)
    {
        try
        {
            var discussion = await _db.Discussions.FirstOrDefaultAsync(d => d.Id == id);


            if (discussion is null)
            {
                return false;
            }

            discussion.Topic = topic;
            discussion.Body = body;
            discussion.Updated = DateTime.Now;

            await _db.SaveChangesAsync();
            _logger.LogInformation("Updated discussion {DiscussionId}", id);
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Could not update discussion {DiscussionId}", id);
            return false;
        }
    }

    public async Task<bool> DeleteDiscussion(string id)
    {
        try
        {
            var discussion = await FetchDiscussion(id);

            if (discussion == null)
            {
                return false;
            }

            var comments = await _db.Comments.Where(c => c.DiscussionId == id).ToListAsync();

            _db.Comments.RemoveRange(comments);
            _db.Discussions.Remove(discussion);
            await _db.SaveChangesAsync();

            _logger.LogInformation("Deleted discussion {DiscussionId} and {CommentCount} comments", id, comments.Count);
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Could not delete discussion {DiscussionId}", id);
            return false;
        }
    }

}

