using System.ComponentModel.DataAnnotations;

namespace Plumbix_project.ViewModels;

public class PartViewModel
{
    public int PartId { get; set; }

    [Required(ErrorMessage = "Supplier is required.")]
    public int SupplierId { get; set; }

    [Required(ErrorMessage = "Part name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Part name must be 2-100 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Part type is required.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Part type must be 2-50 characters.")]
    public string PartType { get; set; } = string.Empty;

    [Required(ErrorMessage = "Unit is required.")]
    [StringLength(20, MinimumLength = 1, ErrorMessage = "Unit must be 1-20 characters.")]
    public string Unit { get; set; } = string.Empty;
}