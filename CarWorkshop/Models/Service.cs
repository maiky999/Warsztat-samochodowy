using System.ComponentModel.DataAnnotations;

namespace CarWorkshop.Models;

public class Service
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Podaj nazwę usługi.")]
    [StringLength(100, ErrorMessage = "Nazwa może mieć maksymalnie 100 znaków.")]
    [Display(Name = "Nazwa")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Opis może mieć maksymalnie 500 znaków.")]
    [Display(Name = "Opis")]
    public string? Description { get; set; }

    [Range(1, 100000, ErrorMessage = "Cena musi wynosić od 1 do 100 000 zł.")]
    [Display(Name = "Cena (zł)")]
    public int Price { get; set; }

    [Range(15, 600, ErrorMessage = "Czas musi wynosić od 15 do 600 minut.")]
    [Display(Name = "Czas wykonania (min)")]
    public int DurationMinutes { get; set; }

    public List<Reservation> Reservations { get; set; } = new();
}
