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
        [Display(Name = "Session title")]
        required public string Title { get; set; }

        [Required, StringLength(256)]
        [Display(Name = "Session speaker")]
        required public string Speaker { get; set; }

        [Required, Column(TypeName = "timestamp without time zone")]
        [Display(Name = "Session start time")]
        required public DateTime StartTime { get; set; }

        [Required, Column(TypeName = "timestamp without time zone")]
        [Display(Name = "Session end time")]
        required public DateTime EndTime { get; set; }

        [Required, StringLength(128)]
        [Display(Name = "Session location")]
        required public string Room { get; set; }

        [Required, ForeignKey("Event")]
        public int EventId { get; set; }
        // Navigational property
        public virtual Event Event { get; set; }

    }
}
