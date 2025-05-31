namespace StreamingWebAPI.Models
{
    public class SupportService
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public  string Email { get; set; }
        public string PhoneNumber { get; set; }
        public ApplicationUser User { get; set; }
        public string UserId { get; set; }
        public  string Message { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
