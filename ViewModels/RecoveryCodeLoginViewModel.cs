using System.ComponentModel.DataAnnotations;

namespace Discussions.ViewModels;

public class RecoveryCodeLoginViewModel
{
    [Required(ErrorMessage = "Enter one of your recovery codes.")]
    public string Code { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}
