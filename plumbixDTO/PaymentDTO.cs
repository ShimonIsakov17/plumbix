using System;

namespace plumbixDTO;

public class PaymentDTO
{
    public int PaymentId { get; set; }
    public int JobId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; } = DateTime.Today;
    public string PaymentType { get; set; } = "Final Payment";
}