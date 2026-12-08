using Discussions.Models;

namespace Discussions.DAL;

public interface ITwoFactorRepository
{
    Task<User?> FindById(string id);
    Task<int> CountUnusedRecoveryCodes(string userId);
}
