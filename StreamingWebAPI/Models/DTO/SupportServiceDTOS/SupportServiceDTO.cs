namespace StreamingWebAPI.Models.DTO.SupportServiceDTOS
{
    public class SupportServiceDTO
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public required string Email { get; set; }
        public string PhoneNumber { get; set; }
        public ApplicationUser User { get; set; }
        public required string Message { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
