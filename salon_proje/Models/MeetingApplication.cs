namespace MeetingApp.Models
{
    public class MeetingApplication
    {
        public int Id { get; set; }
        public int MeetingId { get; set; }
        public string MeetingTitle { get; set; }
        public int UserId { get; set; }
        public string UserFullName { get; set; }
        public string UserEmail { get; set; }
        public ApplicationStatus Status { get; set; }
        public DateTime AppliedAt { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public bool IsLateRejected { get; set; }
        public bool IsEarlyLeaver { get; set; }
    }
}