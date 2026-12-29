using Plumbix_project.Attributes;
using System;
using System.ComponentModel.DataAnnotations;

namespace Plumbix_project.ViewModels;

public class PaymentViewModel
{
    public int PaymentId { get; set; }

    [Required(ErrorMessage = "Job is required.")]
    public int JobId { get; set; }

    [Required(ErrorMessage = "Amount is required.")]
    [Range(0.01, 500000, ErrorMessage = "Amount must be greater than zero.")]
    [WholeNumber(ErrorMessage = "Enter whole shekels only.")]
    public decimal Amount { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime PaymentDate { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Payment type is required.")]
    [RegularExpression(@"^(Arrival Fee|Advance|Final Payment)$", ErrorMessage = "Invalid payment type.")]
    public string PaymentType { get; set; } = "Final Payment";
}