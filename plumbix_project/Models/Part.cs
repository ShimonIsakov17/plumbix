using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plumbix_project.Models
{
    [Table("Parts")]
    public class Part
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Part ID")]
        public int PartId { get; set; }

        [Required(ErrorMessage = "Supplier is required.")]
        [Display(Name = "Supplier ID")]
        public int SupplierId { get; set; }

        [Required(ErrorMessage = "Part name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Part name must be between 2 and 100 characters.")]
        [Display(Name = "Part name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Part type is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Part type must be between 2 and 50 characters.")]
        [Display(Name = "Part type")]
        public string PartType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Unit is required.")]
        [StringLength(20, MinimumLength = 1, ErrorMessage = "Unit must be between 1 and 20 characters.")]
        [Display(Name = "Unit")]
        public string Unit { get; set; } = string.Empty;

        // Navigation properties
        [ForeignKey(nameof(SupplierId))]
        public virtual Supplier? Supplier { get; set; }

        // Navigation: job assignments using this part (1:N)
        public virtual ICollection<JobPart> JobParts { get; set; } = new List<JobPart>();
    }
}