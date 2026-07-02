namespace Pharmacy.Models
{
    public class Notifications
    {
        // Id
        public int Id { get; set; }
        // Title
        public string Title { get; set; }
        // Message
        public string Message { get; set; }
        // IsRead
        public bool IsRead { get; set; }
        // CreatedAt
        public DateTime CreatedAt { get; set; }
    }
}
