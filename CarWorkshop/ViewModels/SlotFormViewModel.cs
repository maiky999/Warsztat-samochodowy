using System.ComponentModel.DataAnnotations;

namespace CarWorkshop.ViewModels;

public class SlotFormViewModel
{
    [Required(ErrorMessage = "Wybierz dzień.")]
    [DataType(DataType.Date)]
    [Display(Name = "Dzień")]
    public DateTime? Date { get; set; }

    [Range(6, 20)]
    [Display(Name = "Od godziny")]
    public int FromHour { get; set; } = 8;

    [Range(6, 20)]
    [Display(Name = "Do godziny")]
    public int ToHour { get; set; } = 15;
}
