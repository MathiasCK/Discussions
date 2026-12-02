using Discussions.Models;

namespace Discussions.DAL;

public interface ILoginRepository
{
    Task<string> CheckUserCredentials(User user);
    Task CreateSession(User user);
}
