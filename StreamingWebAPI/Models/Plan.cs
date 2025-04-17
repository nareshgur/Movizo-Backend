using StreamingAppBackend.Helpers;
using System.ComponentModel.DataAnnotations;

namespace StreamingAppBackend.Models
{
    public class Plan
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public PlanType Name { get; set; }
        public string? Description { get; set; }
        [Required]
        public double Price { get; set; }
        [Required]
        public int Duration { get; set; }
        [Required]
        public string Resolution { get; set; }
        public double Discount { get; set; } = 0;
        public IEnumerable<Subscription> Subscriptions { get; set; }
    }
}
