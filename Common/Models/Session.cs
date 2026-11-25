using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.Models
{
    public class Session
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; private set; }

        [Required, StringLength(256)]
        required public string Title { get; set; }

        [Required, StringLength(256)]
        required public string Speaker { get; set; }

        [Required, Column(TypeName = "timestamp without time zone")]
        required public DateTime StartTime { get; set; }

        [Required, Column(TypeName = "timestamp without time zone")]
        required public DateTime EndTime { get; set; }

        [Required, StringLength(128)]
        required public string Room { get; set; }

        [Required, ForeignKey("Event")]
        public int EventId { get; set; }
        // Navigational property
        public virtual Event Event { get; set; }

    }
}
