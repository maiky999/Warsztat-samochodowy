using CarWorkshop.Models;

namespace CarWorkshop.ViewModels;

public class DashboardViewModel
{
    public int PendingCount { get; set; }
    public int UpcomingApprovedCount { get; set; }
    public int FreeSlotsCount { get; set; }
    public int AllCount { get; set; }
    public List<Reservation> Pending { get; set; } = new();
    public List<ServiceStat> TopServices { get; set; } = new();
}

public record ServiceStat(string Name, int Count);
