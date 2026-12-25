using System;

namespace plumbixDTO;

public class JobDTO
{
    public int JobId { get; set; }
    public int ClientId { get; set; }
    public int? HandledByUserId { get; set; }
    public int ServiceTypeId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string JobAddress { get; set; } = string.Empty;
    public string Urgency { get; set; } = "Medium";
    public decimal? Price { get; set; }
    public DateTime RequestDate { get; set; } = DateTime.Today;
    public string Status { get; set; } = "New";
}