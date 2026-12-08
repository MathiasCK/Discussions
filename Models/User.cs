namespace Discussions.Models;

public class User
{
    public string? TotpSecret { get; set; }
    public DateTime? TotpEnabledAt { get; set; }
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

