using Plumbix_project.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Plumbix_project.ViewModels;

/// <summary>What a manager may change in a job: also the employee, the urgency and the price.</summary>
public class JobUpdateViewModel : JobStatusViewModel
{
    public int HandledByUserId { get; set; }

    [Required(ErrorMessage = "Urgency level is required.")]
    [RegularExpression(@"^(Low|Medium|High|Urgent)$", ErrorMessage = "Invalid urgency level.")]
    public string Urgency { get; set; } = string.Empty;

    [Range(0, 500000, ErrorMessage = "Price must be between 0 and 500,000.")]
    [WholeNumber(ErrorMessage = "Enter whole shekels only.")]
    public decimal? Price { get; set; }
}
