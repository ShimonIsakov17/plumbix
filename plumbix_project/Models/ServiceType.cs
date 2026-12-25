using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plumbix_project.Models
{
    /// <summary>A plumbing service category (ServiceTypes table).</summary>
    [Table("ServiceTypes")]
    public class ServiceType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Service Type ID")]
        public int ServiceTypeId { get; set; }

        [Required(ErrorMessage = "Service name is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Service name must be between 2 and 50 characters.")]
        [Display(Name = "Service name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Description is too long (max 200 characters).")]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        // Navigation: jobs under this service type (1:N)
        public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();
    }
}