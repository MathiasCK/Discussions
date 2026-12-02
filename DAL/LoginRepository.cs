using Discussions.Extensions;
using Discussions.Models;
using Microsoft.EntityFrameworkCore;

namespace Discussions.DAL;

public class LoginRepository : ILoginRepository
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<LoginRepository> _logger;
    private readonly DB _db;

    public LoginRepository(IHttpContextAccessor httpContextAccessor, ILogger<LoginRepository> logger, DB db)
    {
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
        _db = db;
    }

    public async Task<string> CheckUserCredentials(User user)
    {
        try
        {
            var existingUser = await _db.Users.FirstOrDefaultAsync(u => u.Email == user.Email);

            if (existingUser == null)
            {
                return "No user found with email " + user.Email;
            }

            var valid = BCrypt.Net.BCrypt.Verify(user.Password, existingUser.Password);

            if (valid)
            {
                await CreateSession(existingUser);
            }

            return valid ? "OK" : "Password is incorrect";
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Could not verify credentials for {Email}", user.Email);
            return "There was an error logging in user, please try again later";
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
