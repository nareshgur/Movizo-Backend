using StreamingWebAPI.Constants;
using StreamingWebAPI.Models;

namespace StreamingWebAPI.Models
{
    public class PaymentMethod
    {
        public int Id { get; set; }
        public PaymentTypes  PaymentType { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

    }
}
