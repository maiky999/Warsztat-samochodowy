using CarWorkshop.Models;

namespace CarWorkshop.ViewModels;

public class SlotWeekViewModel
{
    public DateTime WeekStart { get; set; }
    public List<DateTime> Days { get; set; } = new();
    public List<int> Hours { get; set; } = new();
    public List<TimeSlot> Slots { get; set; } = new();

    public TimeSlot? Find(DateTime start) => Slots.FirstOrDefault(s => s.Start == start);
}
