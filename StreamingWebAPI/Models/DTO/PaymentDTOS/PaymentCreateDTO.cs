namespace StreamingWebAPI.Models.DTO.PaymentDTOS
{
    public class PaymentCreateDTO
    {
        public string UserId { get; set; }
        public double Amount { get; set; }

        public int PlanId { get; set; } 

        // Optional: You could still allow frontend to pre-select method type (not required)
        public string? PreferredMethodType { get; set; }
    }
}
