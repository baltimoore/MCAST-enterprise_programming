using System.ComponentModel.DataAnnotations;

namespace Frontend.FormModels.Events;

public class CreateSessionRequest : IValidatableObject
{
    [Required, StringLength(256)]
    public string Title { get; set; } = "";

    [Required, StringLength(256)]
    public string Speaker { get; set; } = "";

    [Required]
    public DateTime StartTime { get; set; }

    [Required]
    public DateTime EndTime { get; set; }

    [Required, StringLength(128)]
    public string Room { get; set; } = "";



    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext
    ) {
        if (EndTime <= StartTime)
        {
            yield return new ValidationResult(
                "End time must be after start time.",
                new[] { nameof(EndTime) });
        }
    }
}
