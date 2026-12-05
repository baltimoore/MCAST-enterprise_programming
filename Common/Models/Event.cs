using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.Models
{
    public class Event
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; private set; }

        [Required, StringLength(256)]
        required public string Title { get; set; }

        [Required, Column(TypeName = "text")]
        required public string Description { get; set; }

        [Required, Column(TypeName = "timestamp without time zone")]
        required public DateTime Date { get; set; }

        [Required, StringLength(256)]
        required public string Venue { get; set; }

        [Required, StringLength(128)]
        required public string Category { get; set; }

        [Required, StringLength(256)]
        required public string Organizer { get; set; }

        [Required, Range(0, 100000000), Column(TypeName = "numeric(10,2)")]
        required public decimal TicketPrice { get; set; }

        [Required, Range(1, 1000000)]
        required public int Capacity { get; set; }

        [StringLength(2048)]
        public string? ImagePath { get; set; }

        // navigational property
        public virtual ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}
