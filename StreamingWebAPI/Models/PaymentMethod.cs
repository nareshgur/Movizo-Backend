using StreamingWebAPI.Helpers;
using StreamingWebAPI.Models;

namespace StreamingWebAPI.Models
{
    public class PaymentMethod
    {
        public int Id { get; set; }
        public PaymentTypes  PaymentType { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }

    }
}
