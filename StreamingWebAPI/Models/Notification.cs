using StreamingWebAPI.Constants;

namespace StreamingWebAPI.Models
{
    public class Notification
    {
        public int Id { get; set; }

        // Who the notification is for
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        // The content of the notification
        public string Title { get; set; }           // e.g. "New Season Released!"
        public string Message { get; set; }         // e.g. "Stranger Things Season 4 is now available."

        // Optional: related content

        public string Email { get; set; }   

        public int? ContentId { get; set; }           // If it's related to a movie/show
        public Content Content { get; set; }

        // Notification type (enum)
        public NotificationType Type { get; set; }  // E.g., NewContent, Subscription, Alert

        public DateTime CreatedAt { get; set; }

        public bool IsRead { get; set; } = false;
    }
}
