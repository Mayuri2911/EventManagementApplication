using System.ComponentModel.DataAnnotations;

namespace BlazorApp.Model
{
    public class EvetDto
    {

       
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime Startdate { get; set; } = DateTime.Now;
        public DateTime? Enddate { get; set; }
        public bool AllDay { get; set; }
    }
}
