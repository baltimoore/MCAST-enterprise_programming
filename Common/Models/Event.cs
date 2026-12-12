using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.Models
{
    public class Event
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; private set; }

        [Required, StringLength(256)]
        [Display(Name ="Event title")]
        required public string Title { get; set; }

        [Required, Column(TypeName = "text")]
        [Display(Name = "Event description")]
        required public string Description { get; set; }

        [Required, Column(TypeName = "timestamp without time zone")]
        [Display(Name = "Event start time")]
        required public DateTime Date { get; set; }

        [Required, StringLength(256)]
        [Display(Name = "Event location")]
        required public string Venue { get; set; }

        [Required, StringLength(128)]
        [Display(Name = "Event category")]
        required public string Category { get; set; }

        [Required, StringLength(256)]
        [Display(Name = "Event organizer")]
        required public string Organizer { get; set; }

        [Required, Range(0, 100000000), Column(TypeName = "numeric(10,2)")]
        [Display(Name = "Event ticket price")]
        required public decimal TicketPrice { get; set; }

        [Required, Range(1, 1000000)]
        [Display(Name = "Event capacity")]
        required public int Capacity { get; set; }

        [StringLength(2048)]
        [Display(Name = "Event poster image")]
        public string? ImagePath { get; set; }

        // navigational property
        public virtual ICollection<Session> Sessions { get; set; } = [];
    }
}
