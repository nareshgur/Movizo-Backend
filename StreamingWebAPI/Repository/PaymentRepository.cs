using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Razorpay.Api;
using StreamingWebAPI.Constants;
using StreamingWebAPI.Data;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.PaymentDTOS;
using StreamingWebAPI.Repository.IRepository;
using Payment = StreamingWebAPI.Models.Payment;
using Subscription = StreamingWebAPI.Models.Subscription;

namespace StreamingWebAPI.Repository
{
    public class PaymentRepository : Repository<Payment>, IPaymentRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger _logger;
        private readonly IConfiguration _iconfig;
        public PaymentRepository(ApplicationDbContext applicationDbContext, ILogger logger, IConfiguration iconfig) : base(applicationDbContext)
        {
            _context = applicationDbContext;
            _logger = logger;
            _iconfig = iconfig;
        }

        public async Task<object> CreatePaymentAsync(PaymentCreateDTO paymentDto)
        {
            _logger.LogInformation("Creating payment order for: {@paymentDto}", paymentDto);

            var client = new RazorpayClient(
                _iconfig["Razorpay:key"],
                _iconfig["Razorpay:secretKey"]
            );

            var options = new Dictionary<string, object>
        {
            { "amount", Convert.ToInt32(paymentDto.Amount * 100) },
            { "currency", "INR" },
            { "receipt", $"rcpt_{Guid.NewGuid().ToString().Substring(0, 10)}" }
        };

            var order = client.Order.Create(options);

            var newPayment = new Payment
            {
                UserId = paymentDto.UserId,
                Amount = paymentDto.Amount,
                PaymentDate = DateTime.UtcNow,
                Status = PaymentStatus.Fail,
                RazorpayOrderId = order["id"].ToString(),
                RazorpayPaymentId = null,
                PaymentMethodId = null,
                PlanId = paymentDto.PlanId
            };

            _context.Payments.Add(newPayment);
            await _context.SaveChangesAsync();

            return new 
            {
                orderId = order["id"].ToString(),
                amount = order["amount"],
                currency = order["currency"],
                paymentId = newPayment.Id
            };

        }

        public async Task<object> Verification(RazorpayPaymentResponse payment)
        {
            _logger.LogInformation("Verifying payment: {@payment}", payment);

            var client = new RazorpayClient(
                _iconfig["Razorpay:key"],
                _iconfig["Razorpay:secretKey"]
            );

            var options = new Dictionary<string, string>
        {
            { "razorpay_order_id", payment.razorpay_order_id },
            { "razorpay_payment_id", payment.razorpay_payment_id },
            { "razorpay_signature", payment.razorpay_signature }
        };

            Utils.verifyPaymentSignature(options);

            var fetchedPayment = client.Payment.Fetch(payment.razorpay_payment_id);
            string methodType = fetchedPayment["method"];

            var dbPayment = await _context.Payments
                .FirstOrDefaultAsync(p => p.RazorpayOrderId == payment.razorpay_order_id);

            if (dbPayment == null)
                throw new Exception("Payment record not found");

            var paymentMethod = await _context.PaymentMethods
                .FirstOrDefaultAsync(pm => pm.PaymentType.ToLower() == methodType.ToLower() && pm.UserId == dbPayment.UserId);

            if (paymentMethod == null)
            {
                paymentMethod = new PaymentMethod
                {
                    PaymentType = methodType,
                    UserId = dbPayment.UserId
                };

                _context.PaymentMethods.Add(paymentMethod);
                await _context.SaveChangesAsync();
            }

            dbPayment.Status = PaymentStatus.Success;
            dbPayment.PaymentDate = DateTime.UtcNow;
            dbPayment.RazorpayPaymentId = payment.razorpay_payment_id;
            dbPayment.PaymentMethodId = paymentMethod.Id;

            var subscription = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.UserId == dbPayment.UserId && s.Status != Status.Active);

            if (subscription != null)
            {
                subscription.Status = Status.Active;
                subscription.StartDate = DateTime.UtcNow;
                subscription.EndDate = DateTime.UtcNow.AddMonths(1);
                subscription.PlanId = dbPayment.PlanId;
            }
            else
            {
                var newSubscription = new Subscription
                {
                    UserId = dbPayment.UserId,
                    PlanId = dbPayment.PlanId,
                    StartDate = DateTime.UtcNow,
                    EndDate = DateTime.UtcNow.AddMonths(1),
                    Status = Status.Active
                };

                _context.Subscriptions.Add(newSubscription);
            }

            await _context.SaveChangesAsync();

            return new { message = "Payment verified and subscription activated." };
        }

      
    }
}
