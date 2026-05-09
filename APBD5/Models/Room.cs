namespace APBD5.Models;
using System.ComponentModel.DataAnnotations;

public class Room
{
    public int Id { get; set; }
 
    [Required(ErrorMessage = "Nazwa sali jest wymagana")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Nazwa musi mieć od 1 do 100 znaków")]
    public string Name { get; set; } = string.Empty;
 
    [Required(ErrorMessage = "Kod budynku jest wymagany")]
    [StringLength(10, MinimumLength = 1, ErrorMessage = "Kod budynku musi mieć od 1 do 10 znaków")]
    public string BuildingCode { get; set; } = string.Empty;
 
    public int Floor { get; set; }
 
    [Range(1, 500, ErrorMessage = "Pojemność musi być większa od 0 i nie przekraczać 500")]
    public int Capacity { get; set; }
 
    public bool HasProjector { get; set; }
 
    public bool IsActive { get; set; }
}
