using Discussions.Models;

namespace Discussions.DAL
{
    public interface ICommentsRepository
    {
        Task<bool> CreateComment(Comment comment);
        Task<bool> DeleteComment(string id);
    }
}
