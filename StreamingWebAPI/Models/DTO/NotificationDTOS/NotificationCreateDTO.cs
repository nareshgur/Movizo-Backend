using StreamingWebAPI.Helpers;

namespace StreamingWebAPI.Models.DTO.NotificationDTOS
{
    public class NotificationCreateDTO
    {
        public int UserId { get; set; }

        public string Title { get; set; }

        public string Message { get; set; }

        public int? ContentId { get; set; }

        public NotificationType Type { get; set; }
    }
}
