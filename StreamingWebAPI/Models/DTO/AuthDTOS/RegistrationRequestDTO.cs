using StreamingWebAPI.Helpers;

namespace StreamingWebAPI.Models.DTO.AuthDTOS
{
    public class RegistrationRequestDTO
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Name { get; set; }

        public string Email { get; set; }
        public string Password { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public RolesDTO Role { get; set; }
        
    }
}
