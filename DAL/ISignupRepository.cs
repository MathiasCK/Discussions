using Discussions.Models;

namespace Discussions.DAL;

public interface ISignupRepository
{
    Task CreateSession(User user);
    Task<String> CreateUser(User user);

}

