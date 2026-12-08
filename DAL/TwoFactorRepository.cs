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

    public async Task<bool> EnableTotp(string userId, string protectedSecret, IReadOnlyList<string> codeHashes)
    {
        try
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                _logger.LogWarning("Could not enable TOTP for {UserId}: user not found", userId);
                return false;
            }

            var existing = await _db.RecoveryCodes.Where(c => c.UserId == userId).ToListAsync();
            _db.RecoveryCodes.RemoveRange(existing);

            user.TotpSecret = protectedSecret;
            user.TotpEnabledAt = DateTime.Now;

            _db.RecoveryCodes.AddRange(codeHashes.Select(hash => new RecoveryCode
            {
                Id = Guid.NewGuid().ToString(),
                UserId = userId,
                CodeHash = hash,
            }));

            await _db.SaveChangesAsync();
            _logger.LogInformation("Enabled TOTP for {UserId}", userId);
            return true;


        }
        catch (Exception e)
        {
            _logger.LogError(e, "Could not enable TOTP for {UserId}", userId);
            return false;
        }
    }

    public async Task<bool> ConsumeRecoveryCode(string userId, string codeHash)
    {
        try
        {
            var code = await _db.RecoveryCodes
           .FirstOrDefaultAsync(c => c.UserId == userId && c.CodeHash == codeHash && c.UsedAt == null);

            if (code is null)
            {
                return false;
            }

            code.UsedAt = DateTime.Now;
            await _db.SaveChangesAsync();

            _logger.LogInformation("Consumed a recovery code for {UserId}", userId);
            return true;

        }
        catch (Exception e)
        {
            _logger.LogError(e, "Could not consume recovery code for {UserId}", userId);
            return false;
        }
    }
}

