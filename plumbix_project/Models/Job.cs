using Plumbix_project.Attributes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plumbix_project.Models
{
    /// <summary>A service call / plumbing job (Jobs table).</summary>
    [Table("Jobs")]
    public class Job
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Job ID")]
        public int JobId { get; set; }

        [Required(ErrorMessage = "Client is required.")]
        [Display(Name = "Client ID")]
        public int ClientId { get; set; }

        [Display(Name = "Handled by User ID")]
        public int? HandledByUserId { get; set; }

        [Required(ErrorMessage = "Service type is required.")]
        [Display(Name = "Service Type ID")]
        public int ServiceTypeId { get; set; }

        [Required(ErrorMessage = "Job description is required.")]
        [StringLength(500, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 500 characters.")]
        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Job address is required.")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Job address must be between 5 and 200 characters.")]
        [Display(Name = "Job address")]
        public string JobAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Urgency level is required.")]
        [RegularExpression(@"^(Low|Medium|High|Urgent)$", ErrorMessage = "Urgency must be Low, Medium, High, or Urgent.")]
        [StringLength(20)]
        [Display(Name = "Urgency")]
        public string Urgency { get; set; } = "Medium";

        [Range(0, 1000000, ErrorMessage = "Price must be a non-negative amount.")]
        [DataType(DataType.Currency)]
        [Display(Name = "Price")]
        [WholeNumber(ErrorMessage = "Enter whole shekels only.")]
        public decimal? Price { get; set; }

        [Required(ErrorMessage = "Request date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Request date")]
        public DateTime RequestDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Status is required.")]
        [RegularExpression(@"^(New|Waiting for Parts|In Progress|Completed)$", ErrorMessage = "Invalid job status.")]
        [StringLength(30)]
        [Display(Name = "Status")]
        public string Status { get; set; } = "New";

        // Navigation properties
        [ForeignKey(nameof(ClientId))]
        public virtual Client? Client { get; set; }

        [ForeignKey(nameof(HandledByUserId))]
        public virtual User? HandledByUser { get; set; }

        [ForeignKey(nameof(ServiceTypeId))]
        public virtual ServiceType? ServiceType { get; set; }

        // Navigation: payments and parts linked to this job (1:N)
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public virtual ICollection<JobPart> JobParts { get; set; } = new List<JobPart>();
    }
}