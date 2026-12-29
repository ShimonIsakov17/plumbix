using System.ComponentModel.DataAnnotations;

namespace Plumbix_project.ViewModels;

/// <summary>The request form on the home page. It creates a job, and a client if needed.</summary>
public class ServiceRequestViewModel
{
    [Required(ErrorMessage = "First name is required.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "First name must be 2-50 characters.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Last name must be 2-50 characters.")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [RegularExpression(@"^0\d{1,2}-?\d{7}$", ErrorMessage = "Enter a valid phone number (e.g., 052-1234567).")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Address is required.")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Address must be 5-200 characters.")]
    public string Address { get; set; } = string.Empty;

    public int ServiceTypeId { get; set; }

    [Required(ErrorMessage = "Urgency level is required.")]
    [RegularExpression(@"^(Low|Medium|High|Urgent)$", ErrorMessage = "Invalid urgency level.")]
    public string Urgency { get; set; } = "Medium";

    [Required(ErrorMessage = "Problem description is required.")]
    [StringLength(500, MinimumLength = 5, ErrorMessage = "Description must be 5-500 characters.")]
    public string Description { get; set; } = string.Empty;
}
