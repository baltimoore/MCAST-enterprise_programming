using System.ComponentModel.DataAnnotations;

namespace Frontend.FormModels.Events;

public class EditEventRequest
{
    [StringLength(256)]
    public string? Title { get; set; }

    //[Required]
    public string? Description { get; set; }

    //[Required]
    public DateTime? Date { get; set; }

    [StringLength(256)]
    public string? Venue { get; set; }

    [StringLength(128)]
    public string? Category { get; set; }

    [StringLength(256)]
    public string? Organizer { get; set; }

    [Range(0, 100000000)]
    public decimal? TicketPrice { get; set; }

    [Range(1, 1000000)]
    public int? Capacity { get; set; }

    [StringLength(2048)]
    public string? ImagePath { get; set; }
}
