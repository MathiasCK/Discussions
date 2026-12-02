using Discussions.Extensions;
using Discussions.Models;
using Microsoft.EntityFrameworkCore;

namespace Discussions.DAL;

public class SignupRepository : ISignupRepository
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<SignupRepository> _logger;
    private readonly DB _db;

    public SignupRepository(IHttpContextAccessor httpContextAccessor, ILogger<SignupRepository> logger, DB db)
    {
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
        _db = db;
    }

    public async Task<string> CreateUser(User user)
    {
        try
        {
            var userExists = await _db.Users.FirstOrDefaultAsync(u => u.Email == user.Email);

            if (userExists != null)
            {
                return "User with email " + user.Email + " already exists";
            }

            user.Id = Guid.NewGuid().ToString();
            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);

            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            _logger.LogInformation("Created user {UserId}", user.Id);

            await CreateSession(user);

            return "OK";
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Could not create user for {Email}", user.Email);
            return "There was an error creating user, please try again later";
        }
    }

    public async Task CreateSession(User user)
    {
        try
        {
            var httpContext = _httpContextAccessor.HttpContext;

            if (httpContext is null)
            {
                return;
            }

            await httpContext.SignInUserAsync(user);

            _logger.LogInformation("Started session for {UserId}", user.Id);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Could not start session for {UserId}", user.Id);
        }
    }

}
