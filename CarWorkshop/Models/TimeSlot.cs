namespace CarWorkshop.Models;

public class TimeSlot
{
    public int Id { get; set; }

    public DateTime Start { get; set; }

    public List<Reservation> Reservations { get; set; } = new();

    public bool IsTaken => Reservations.Any(r => r.IsActive);
}
