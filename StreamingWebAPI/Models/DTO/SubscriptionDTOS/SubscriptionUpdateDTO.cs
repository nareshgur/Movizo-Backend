using StreamingWebAPI.Constants;

using System.ComponentModel.DataAnnotations;

namespace StreamingWebAPI.Models.DTO.SubscriptionDTOS
{
    public class SubscriptionUpdateDTO
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string UserId { get; set; }
        [Required]
        public int PlanId { get; set; }
        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        public DateTime EndDate { get; set; }
        public Status Status { get; set; }
        //public ApplicationUser User { get; set; }
        //public Plan Plan { get; set; }
    }
}
