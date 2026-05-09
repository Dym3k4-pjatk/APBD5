using System.ComponentModel.DataAnnotations;

namespace APBD5.Models;

public class Reservation : IValidatableObject
{
    public int Id { get; set; }

    [Required]
    public int RoomId { get; set; }

    [Required]
    [MaxLength(200)]
    public string OrganizerName { get; set; } = "";

    [Required]
    [MaxLength(500)]
    public string Topic { get; set; } = "";

    public DateOnly Date { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    [Required]
    public string Status { get; set; } = "planned";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndTime <= StartTime)
        {
            yield return new ValidationResult(
                "End time must be later than start time",
                new List<string> { "EndTime" }
            );
        }
    }
}