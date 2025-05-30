using StreamingWebAPI.Constants;
using StreamingWebAPI.Models.DTO.ContentDTOS;
using System.Text.Json.Serialization;

namespace StreamingWebAPI.Models.DTO.NotificationDTOS
{
    public class NotificationDTO
    {
        public int Id { get; set; }

        public string UserId { get; set; }

        public string Title { get; set; }

        public string Message { get; set; }

        public string Email { get; set; }

        public int? ContentId { get; set; }

        public ContentDTO? Content { get; set; }

        [JsonIgnore]
        public ApplicationUser? User { get; set; }

        public NotificationType Type { get; set; } // Enum as string

        public DateTime CreatedAt { get; set; }

        public bool IsRead { get; set; }
    }
}
