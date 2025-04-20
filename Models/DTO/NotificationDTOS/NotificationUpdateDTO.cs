namespace StreamingWebAPI.Models.DTO.NotificationDTOS
{
    public class NotificationUpdateDTO
    {
        public string Title { get; set; }

        public string Message { get; set; }

        public bool IsRead { get; set; }
    }
}
