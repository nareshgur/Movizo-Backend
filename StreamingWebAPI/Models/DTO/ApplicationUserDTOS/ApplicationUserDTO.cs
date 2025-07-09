namespace StreamingWebAPI.Models.DTO.ApplicationUserDTOS
{
    public class ApplicationUserDTO
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string Email { get; set; }
        public string LastName { get; set; }
        public DateTime? JoinedDate { get; set; } = DateTime.UtcNow;
        public bool IsVerified { get; set; } = true;
    }
}
