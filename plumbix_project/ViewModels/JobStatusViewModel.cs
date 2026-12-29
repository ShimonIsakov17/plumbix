using System.ComponentModel.DataAnnotations;

namespace Plumbix_project.ViewModels;

/// <summary>What an employee may change in a job: only its status.</summary>
public class JobStatusViewModel
{
    public int JobId { get; set; }

    [Required(ErrorMessage = "Status is required.")]
    [RegularExpression(@"^(New|Waiting for Parts|In Progress|Completed)$", ErrorMessage = "Invalid job status.")]
    public string Status { get; set; } = string.Empty;
}
