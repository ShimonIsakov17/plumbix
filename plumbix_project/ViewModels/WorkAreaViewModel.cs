using plumbixDTO;

namespace Plumbix_project.ViewModels;

/// <summary>Everything the employee page shows. It has no payments, and job prices are left empty.</summary>
public class WorkAreaViewModel
{
    public List<JobDTO> Jobs { get; set; } = new();
    public List<ClientDTO> Clients { get; set; } = new();
    public List<UserDTO> Users { get; set; } = new();
    public List<ServiceTypeDTO> ServiceTypes { get; set; } = new();
    public List<PartDTO> Parts { get; set; } = new();
    public List<SupplierDTO> Suppliers { get; set; } = new();
    public List<JobPartDTO> JobParts { get; set; } = new();
}
