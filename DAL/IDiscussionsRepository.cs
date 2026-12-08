using Discussions.Models;

namespace Discussions.DAL;

public interface IDiscussionsRepository
{
    Task<IEnumerable<Discussion>?> FetchDiscussions();
    Task<Discussion?> FetchDiscussion(string id);
    Task<bool> CreateDiscussion(Discussion discussion, string authorEmail);
    Task<bool> Update(string id, string topic, string body);
    Task<bool> DeleteDiscussion(string id);
}

