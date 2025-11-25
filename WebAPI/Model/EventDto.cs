using System.ComponentModel.DataAnnotations;

namespace WebAPI.Model
{
    public class EventDto
    {

        [Required]
        public string Title { get; set; } = "";

        [MaxLength(500)]
        public string Description { get; set; } = "";

        [Required]
        public DateTime Startdate { get; set; }
        public DateTime Enddate { get; set; }
        public bool AllDay { get; set; }
       
    }
}
