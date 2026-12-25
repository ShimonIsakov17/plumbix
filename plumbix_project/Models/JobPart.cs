using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plumbix_project.Models
{
    /// <summary>Junction table linking jobs and parts (JobParts table, N:N).</summary>
    [Table("JobParts")]
    public class JobPart
    {
        [Key, Column(Order = 0)]
        [Display(Name = "Job ID")]
        public int JobId { get; set; }

        [Key, Column(Order = 1)]
        [Display(Name = "Part ID")]
        public int PartId { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, 10000, ErrorMessage = "Quantity must be between 1 and 10,000.")]
        [Display(Name = "Quantity")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Part status is required.")]
        [RegularExpression(@"^(Not Ordered|Ordered|Received)$", ErrorMessage = "Part status must be Not Ordered, Ordered, or Received.")]
        [StringLength(30)]
        [Display(Name = "Part status")]
        public string PartStatus { get; set; } = "Not Ordered";

        // Navigation properties
        [ForeignKey(nameof(JobId))]
        public virtual Job? Job { get; set; }

        [ForeignKey(nameof(PartId))]
        public virtual Part? Part { get; set; }
    }
}