namespace plumbixDTO;

public class PartDTO
{
    public int PartId { get; set; }
    public int SupplierId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PartType { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
}