using Plumbix_project.Attributes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plumbix_project.Models
{
    /// <summary>A payment recorded for a job (Payments table).</summary>
    [Table("Payments")]
    public class Payment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Payment ID")]
        public int PaymentId { get; set; }

        [Required(ErrorMessage = "Job is required.")]
        [Display(Name = "Job ID")]
        public int JobId { get; set; }

        [Required(ErrorMessage = "Amount is required.")]
        [Range(0.01, 1000000, ErrorMessage = "Amount must be greater than 0.")]
        [DataType(DataType.Currency)]
        [Display(Name = "Amount")]
        [WholeNumber(ErrorMessage = "Enter whole shekels only.")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Payment date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Payment date")]
        public DateTime PaymentDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Payment type is required.")]
        [RegularExpression(@"^(Arrival Fee|Advance|Final Payment)$", ErrorMessage = "Payment type must be Arrival Fee, Advance, or Final Payment.")]
        [StringLength(30)]
        [Display(Name = "Payment type")]
        public string PaymentType { get; set; } = "Final Payment";

        // Navigation property
        [ForeignKey(nameof(JobId))]
        public virtual Job? Job { get; set; }
    }
}