using Discussions.Models;

namespace Discussions.DAL;

public interface ISignupRepository
{
    Task<string> CreateUser(User user);
}
