using System.ComponentModel.DataAnnotations;

namespace Plumbix_project.ViewModels;

/// <summary>A new account: all the user details, plus a password.</summary>
public class NewUserViewModel : UserViewModel
{
    [Required(ErrorMessage = "Password is required.")]
    [StringLength(50, MinimumLength = 6, ErrorMessage = "Password must be 6-50 characters.")]
    public string Password { get; set; } = string.Empty;
}
