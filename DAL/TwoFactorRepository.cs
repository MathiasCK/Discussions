using Discussions.Models;
using Microsoft.EntityFrameworkCore;

namespace Discussions.DAL;

public class TwoFactorRepository : ITwoFactorRepository
{
    private readonly ILogger<TwoFactorRepository> _logger;
    private readonly DB _db;

    public TwoFactorRepository(ILogger<TwoFactorRepository> logger, DB db)
    {
        _logger = logger;
        _db = db;
    }

    public async Task<User?> FindById(string id)
    {
        try
        {
            return await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Could not fetch user {UserId}", id);
            return null;
        }
    }

    public async Task<int> CountUnusedRecoveryCodes(string userId)
    {
        try
        {
            return await _db.RecoveryCodes.CountAsync(c => c.UserId == userId && c.UsedAt == null);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Could not count recovery codes for {UserId}", userId);
            return 0;
        }
    }
}
