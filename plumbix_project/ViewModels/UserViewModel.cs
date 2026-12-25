using System.ComponentModel.DataAnnotations;

namespace Plumbix_project.ViewModels;

public class UserViewModel
{
    public int UserId { get; set; }

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Full name must be 2-100 characters.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [RegularExpression(@"^0\d{1,2}-?\d{7}$", ErrorMessage = "Enter a valid phone number (e.g., 050-1234567).")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Role is required.")]
    [RegularExpression(@"^(Employee|Manager)$", ErrorMessage = "Role must be Employee or Manager.")]
    public string Role { get; set; } = "Employee";
}