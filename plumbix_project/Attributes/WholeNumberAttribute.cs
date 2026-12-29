using System.ComponentModel.DataAnnotations;

namespace Plumbix_project.Attributes
{
    /// <summary>Prices are stored in Access as whole shekels, so 99.5 is not allowed.</summary>
    public class WholeNumberAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value == null)
                return true; // [Required] is responsible for missing values

            return value is decimal amount && amount == decimal.Truncate(amount);
        }
    }
}
