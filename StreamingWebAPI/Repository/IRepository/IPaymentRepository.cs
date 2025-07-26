using Razorpay.Api;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.PaymentDTOS;
using Payment = StreamingWebAPI.Models.Payment;

namespace StreamingWebAPI.Repository.IRepository
{
    public interface IPaymentRepository : IRepository<Payment>
    {
        Task<object> CreatePaymentAsync(PaymentCreateDTO payment);

        Task<object> Verification(RazorpayPaymentResponse payment);
    }
}
