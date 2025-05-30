using StreamingWebAPI.Constants;
//using StreamingWebAPI.Helpers;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace StreamingWebAPI.Models.DTO.SubscriptionDTOS
{
    public class SubscriptionDTO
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

        [JsonIgnore]
        public ApplicationUser User { get; set; }
        [JsonIgnore]
        public Plan Plan { get; set; }
    }
}
