using System.ComponentModel.DataAnnotations;

namespace Discussions.ViewModels;

public class DiscussionFormViewModel
{
  public string? Id { get; set; }

  [Required(ErrorMessage = "A topic is required.")]
  [StringLength(50, ErrorMessage = "Topic must be 50 characters or fewer.")]
  public string Topic { get; set; } = string.Empty;

  [Required(ErrorMessage = "Something to discuss is required.")]
  [StringLength(100, ErrorMessage = "Body must be 100 characters or fewer.")]
  public string Body { get; set; } = string.Empty;
}
