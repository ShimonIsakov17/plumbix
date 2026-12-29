using Plumbix_project.Attributes;
using System;
using System.ComponentModel.DataAnnotations;

namespace Plumbix_project.ViewModels;

public class JobViewModel
{
    public int JobId { get; set; }

    [Required(ErrorMessage = "Client is required.")]
    public int ClientId { get; set; }

    public int? HandledByUserId { get; set; }

    [Required(ErrorMessage = "Service type is required.")]
    public int ServiceTypeId { get; set; }

    [Required(ErrorMessage = "Problem description is required.")]
    [StringLength(500, MinimumLength = 5, ErrorMessage = "Description must be 5-500 characters.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Job address is required.")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Address must be 5-200 characters.")]
    public string JobAddress { get; set; } = string.Empty;

    [Required(ErrorMessage = "Urgency level is required.")]
    [RegularExpression(@"^(Low|Medium|High|Urgent)$", ErrorMessage = "Invalid urgency level.")]
    public string Urgency { get; set; } = "Medium";

    [Range(0, 500000, ErrorMessage = "Price cannot be negative.")]
    [WholeNumber(ErrorMessage = "Enter whole shekels only.")]
    public decimal? Price { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime RequestDate { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Status is required.")]
    [RegularExpression(@"^(New|Waiting for Parts|In Progress|Completed)$", ErrorMessage = "Invalid job status.")]
    public string Status { get; set; } = "New";
}