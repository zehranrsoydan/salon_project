namespace MeetingApp.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string TC { get; set; }
        public string PasswordHash { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsApproved { get; set; }
        public bool IsEarlyLeaver { get; set; }  // Erken çıktıysa başvuru yapamaz
        public DateTime CreatedAt { get; set; }
    }
}