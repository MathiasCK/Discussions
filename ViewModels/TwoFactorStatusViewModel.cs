namespace Discussions.ViewModels;

public class TwoFactorStatusViewModel
{
    public bool Enabled { get; set; }
    public DateTime? EnabledAt { get; set; }
    public int RecoveryCodesRemaining { get; set; }
}
