using System.ComponentModel.DataAnnotations;

namespace Plumbix_project.ViewModels;

public class SupplierViewModel
{
    public int SupplierId { get; set; }

    [Required(ErrorMessage = "Supplier name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Supplier name must be 2-100 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [RegularExpression(@"^0\d{1,2}-?\d{7}$", ErrorMessage = "Enter a valid phone number (e.g., 03-9999991).")]
    public string Phone { get; set; } = string.Empty;
}