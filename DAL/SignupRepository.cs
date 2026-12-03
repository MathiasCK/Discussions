using Discussions.Models;
using Microsoft.EntityFrameworkCore;

namespace Discussions.DAL;

public class SignupRepository : ISignupRepository
{
    private readonly ILogger<SignupRepository> _logger;
    private readonly DB _db;

    public SignupRepository(ILogger<SignupRepository> logger, DB db)
    {
        _logger = logger;
        _db = db;
    }

    public async Task<bool> EmailExists(string email)
    {
        return await _db.Users.AnyAsync(u => u.Email == email);
    }

    public async Task<User?> CreateUser(string email, string password)
    {
        try
        {
            var user = new User
            {
                Id = Guid.NewGuid().ToString(),
                Email = email,
                Password = BCrypt.Net.BCrypt.HashPassword(password)
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            _logger.LogInformation("Created user {UserId}", user.Id);

            return user;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Could not create user for {Email}", email);
            return null;
        }

    }

}
