namespace StreamingWebAPI.Models.DTO.SupportServiceDTOS
{
    public class SupportServiceCreateDTO
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public required string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string UserId { get; set; }
        public required string Message { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
