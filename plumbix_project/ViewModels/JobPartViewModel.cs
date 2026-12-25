using System.ComponentModel.DataAnnotations;

namespace Plumbix_project.ViewModels;

public class JobPartViewModel
{
    [Required(ErrorMessage = "Job is required.")]
    public int JobId { get; set; }

    [Required(ErrorMessage = "Part is required.")]
    public int PartId { get; set; }

    [Required(ErrorMessage = "Quantity is required.")]
    [Range(1, 5000, ErrorMessage = "Quantity must be between 1 and 5,000.")]
    public int Quantity { get; set; } = 1;

    [Required(ErrorMessage = "Part status is required.")]
    [RegularExpression(@"^(Not Ordered|Ordered|Received)$", ErrorMessage = "Invalid part status.")]
    public string PartStatus { get; set; } = "Not Ordered";
}