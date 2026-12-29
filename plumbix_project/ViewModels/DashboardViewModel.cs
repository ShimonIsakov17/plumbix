using plumbixDTO;

namespace Plumbix_project.ViewModels;

/// <summary>Everything the manager page shows: the work area, with prices, plus the payments.</summary>
public class DashboardViewModel : WorkAreaViewModel
{
    public List<PaymentDTO> Payments { get; set; } = new();
}
