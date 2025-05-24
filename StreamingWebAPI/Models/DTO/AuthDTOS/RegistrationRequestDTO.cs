using StreamingWebAPI.Constants;

namespace StreamingWebAPI.Models.DTO.AuthDTOS
{
    public class RegistrationRequestDTO
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? JoinedDate { get; set; }
        public RolesDTO Role { get; set; } = RolesDTO.User;

    }
}
