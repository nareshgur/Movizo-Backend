using StreamingAppBackend.Helpers;
using System.ComponentModel.DataAnnotations;

namespace StreamingAppBackend.Models
{
    public class Subscription
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public User UserId { get; set; }
        public User User { get; set; }
        [Required]
        public Plan PlanId { get; set; }
        public Plan Plan { get; set; }
        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        public DateTime EndDate { get; set; }
        public Status Status { get; set; }

    }
}
