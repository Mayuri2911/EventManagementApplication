namespace WebAPI.Model
{
    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime Startdate { get; set; }

        public DateTime Enddate { get; set; }

        public   bool AllDay { get; set; }

        public DateTime CreatedAt { get; set; }



    }
}
