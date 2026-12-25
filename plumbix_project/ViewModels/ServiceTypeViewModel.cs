using System.ComponentModel.DataAnnotations;

namespace Plumbix_project.ViewModels;

public class ServiceTypeViewModel
{
    public int ServiceTypeId { get; set; }

    [Required(ErrorMessage = "Service name is required.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "Service name must be 2-60 characters.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(250, ErrorMessage = "Description cannot exceed 250 characters.")]
    public string? Description { get; set; }
}