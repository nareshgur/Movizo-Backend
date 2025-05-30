using StreamingWebAPI.Constants;

namespace StreamingWebAPI.Models.DTO.NotificationDTOS
{
    public class NotificationCreateDTO
    {
        public string UserId { get; set; }

        public string Title { get; set; }

        public string Message { get; set; }

        public string Email { get; set; }

        public int? ContentId { get; set; }

        public NotificationType Type { get; set; }
    }
}
