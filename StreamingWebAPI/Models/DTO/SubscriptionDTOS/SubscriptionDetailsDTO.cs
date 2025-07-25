using StreamingWebAPI.Constants;

namespace StreamingWebAPI.Models.DTO.SubscriptionDTOS
{
    public class SubscriptionDetailsDTO
    {
        public string FullName { get; set; }
        public string Email { get; set; }

        public string PlanTitle { get; set; }
        public decimal Price { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public Status Status { get; set; }
    }
}
