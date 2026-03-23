namespace MeetingApp.Models
{
    public class Salon
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Capacity { get; set; }
        public bool IsActive { get; set; }
    }
}