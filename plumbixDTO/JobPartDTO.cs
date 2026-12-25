namespace plumbixDTO;

public class JobPartDTO
{
    public int JobId { get; set; }
    public int PartId { get; set; }
    public int Quantity { get; set; } = 1;
    public string PartStatus { get; set; } = "Not Ordered";
}