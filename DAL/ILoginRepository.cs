using Discussions.Models;

namespace Discussions.DAL;

public interface ILoginRepository
{
    Task<User?> FindByCredentials(string email, string password);
}
