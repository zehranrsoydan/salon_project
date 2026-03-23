namespace MeetingApp.Models
{
    public class Meeting
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int SalonId { get; set; }
        public string SalonName { get; set; }   // JOIN için
        public DateTime MeetingDate { get; set; }
        public DateTime EndTime { get; set; }
        public string QrToken { get; set; }
        public bool IsActive { get; set; }
    }
}