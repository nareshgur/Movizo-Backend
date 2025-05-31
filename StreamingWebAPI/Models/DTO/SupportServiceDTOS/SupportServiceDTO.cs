namespace StreamingWebAPI.Models.DTO.SupportServiceDTOS
{
    public class SupportServiceDTO
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public  string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string UserId { get; set; }
        public  string Message { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
