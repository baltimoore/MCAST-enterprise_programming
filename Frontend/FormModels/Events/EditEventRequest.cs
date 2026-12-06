using System.ComponentModel.DataAnnotations;

namespace Frontend.FormModels.Events;

public class EditEventRequest
{
    [Required, StringLength(256)]
    public string Title { get; set; }

    [Required]
    public string Description { get; set; }

    [Required]
    public DateTime Date { get; set; }

    [Required, StringLength(256)]
    public string Venue { get; set; }

    [Required, StringLength(128)]
    public string Category { get; set; }

    [Required, StringLength(256)]
    public string Organizer { get; set; }

    [Required, Range(0, 100000000)]
    public decimal TicketPrice { get; set; }

    [Required, Range(1, 1000000)]
    public int Capacity { get; set; }

    [StringLength(2048)]
    public string? ImagePath { get; set; }
}
