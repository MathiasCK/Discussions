using Discussions.Models;

namespace Discussions.DAL;

public interface ITwoFactorRepository
{
    Task<User?> FindById(string id);
    Task<int> CountUnusedRecoveryCodes(string userId);
    Task<bool> EnableTotp(string userId, string protectedSecret, IReadOnlyList<string> codeHashes);
    Task<bool> ConsumeRecoveryCode(string userId, string codeHash);
}
