using System.ComponentModel.DataAnnotations;

namespace Discussions.ViewModels;

public class TwoFactorLoginViewModel
{
    [Required(ErrorMessage = "Enter the 6-digit code from your app.")]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "The code is 6 digits.")]
    public string Code { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}
