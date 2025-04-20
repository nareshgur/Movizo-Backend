using StreamingWebAPI.Helpers;
using System.ComponentModel.DataAnnotations;

namespace StreamingWebAPI.Models.DTO.UserDTOS
{
    public class UserUpdateDTO
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public DateTime? JoinedDate { get; set; }
        public RolesDTO Role { get; set; }
    }
}
