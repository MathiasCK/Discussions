using Discussions.Models;

namespace Discussions.DAL;

public interface ISignupRepository
{
    Task<bool> EmailExists(string email);
    Task<User?> CreateUser(string email, string password);
}
