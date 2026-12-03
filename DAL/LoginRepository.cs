using Discussions.Models;
using Microsoft.EntityFrameworkCore;

namespace Discussions.DAL;

public class LoginRepository : ILoginRepository
{
    private readonly ILogger<LoginRepository> _logger;
    private readonly DB _db;

    public LoginRepository(ILogger<LoginRepository> logger, DB db)
    {
        _logger = logger;
        _db = db;
    }

    public async Task<User?> FindByCredentials(string email, string password)
    {
        try
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user is null)
            {
                return null;
            }

            return BCrypt.Net.BCrypt.Verify(password, user.Password) ? user : null;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Could not verify credentials for {Email}", email);
            return null;
        }
    }

}
