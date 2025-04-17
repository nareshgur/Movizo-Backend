
using StreamingAppBackend.Helpers;
using System.ComponentModel.DataAnnotations;

namespace StreamingAppBackend.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public DateOnly DateOfBirth { get; set; }
        public DateTime? JoinedDate { get; set; } = DateTime.Now;
        public bool IsVerified { get; set; } = true;
        //public string? Region { get; set; }
        public RolesDTO Role { get; set; }

        //navigation properties
        public Subscription Subscription { get; set; }
        public IEnumerable<Suggestion> Suggestions { get; set; }
        public IEnumerable<Notification> Notifications { get; set; }

    }
}
