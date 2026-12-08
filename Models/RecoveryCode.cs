namespace Discussions.Models;

public class RecoveryCode
{
    public string Id { get; set; }
    public string UserId { get; set; }
    public string CodeHash { get; set; }
    public DateTime? UsedAt { get; set; }
}

