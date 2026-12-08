using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace CarWorkshop.Models;

public enum ReservationStatus
{
    Pending,
    Approved,
    Rejected,
    Cancelled
}

public class Reservation
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public IdentityUser? User { get; set; }

    [Required(ErrorMessage = "Wybierz usługę.")]
    [Display(Name = "Usługa")]
    public int? ServiceId { get; set; }
    public Service? Service { get; set; }

    [Required(ErrorMessage = "Wybierz godzinę.")]
    [Display(Name = "Godzina")]
    public int? TimeSlotId { get; set; }
    public TimeSlot? TimeSlot { get; set; }

    [Required(ErrorMessage = "Podaj markę i model samochodu.")]
    [StringLength(60, ErrorMessage = "Maksymalnie 60 znaków.")]
    [Display(Name = "Samochód")]
    public string Car { get; set; } = string.Empty;

    [Required(ErrorMessage = "Podaj numer rejestracyjny.")]
    [RegularExpression(@"^[A-Za-z]{1,3} ?[A-Za-z0-9]{3,5}$", ErrorMessage = "Podaj poprawny numer, np. PO 12345.")]
    [Display(Name = "Numer rejestracyjny")]
    public string PlateNumber { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Uwagi mogą mieć maksymalnie 500 znaków.")]
    [Display(Name = "Uwagi")]
    public string? Notes { get; set; }

    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;

    public DateTime CreatedAt { get; set; }

    public bool IsActive => Status is ReservationStatus.Pending or ReservationStatus.Approved;

    public bool CanBeChanged => IsActive && TimeSlot != null && TimeSlot.Start > DateTime.Now;
}
