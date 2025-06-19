using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Razorpay.Api;
using StreamingWebAPI.Constants;
using StreamingWebAPI.Data;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.PaymentDTOS;
using Payment = StreamingWebAPI.Models.Payment;

namespace StreamingWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IConfiguration _iconfig;
        private readonly ApplicationDbContext _context;

        public PaymentController(IConfiguration iconfig, ApplicationDbContext context)
        {
            _iconfig = iconfig;
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] PaymentCreateDTO paymentDto)
        {
            try
            {
                var client = new RazorpayClient(
                    _iconfig["Razorpay:key"],
                    _iconfig["Razorpay:secretKey"]
                );

                var options = new Dictionary<string, object>
                {
                    { "amount", Convert.ToInt32(paymentDto.Amount * 100) },
                    { "currency", "INR" },
                    { "receipt", $"rcpt_{Guid.NewGuid().ToString().Substring(0,10)}" }
                };

                var order = client.Order.Create(options);

                // Find or create a generic "razorpay" method
                //var paymentMethod = await _context.PaymentMethods
                //    .FirstOrDefaultAsync(pm => pm.PaymentType.ToLower() == "razorpay" && pm.UserId == paymentDto.UserId);

                //if (paymentMethod == null)
                //{
                //    paymentMethod = new PaymentMethod
                //    {
                //        PaymentType = "razorpay",
                //        UserId = paymentDto.UserId
                //    };
                //    _context.PaymentMethods.Add(paymentMethod);
                //    await _context.SaveChangesAsync();
                //}

                var newPayment = new Payment
                {
                    UserId = paymentDto.UserId,
                    Amount = paymentDto.Amount,
                    PaymentDate = DateTime.Now,
                    Status = PaymentStatus.Fail,
                    RazorpayOrderId = order["id"].ToString(),
                    RazorpayPaymentId = null,
                    PaymentMethodId = null // Set to null initially, will be updated after verification
                };

                _context.Payments.Add(newPayment);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    orderId = order["id"].ToString(),
                    amount = order["amount"],
                    currency = order["currency"],
                    paymentId = newPayment.Id
                });
            }
            catch (Razorpay.Api.Errors.ServerError ex)
            {
                return StatusCode(500, $"Razorpay Server Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Unexpected Error: {ex.Message}");
            }
        }

        [HttpPost("verify-payment")]
        public async Task<IActionResult> VerifyPayment([FromBody] RazorpayPaymentResponse payment)
        {
            try
            {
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
                string methodType = fetchedPayment["method"]; // "card", "upi", etc.

                var dbPayment = await _context.Payments
                    .FirstOrDefaultAsync(p => p.RazorpayOrderId == payment.razorpay_order_id);

                if (dbPayment == null)
                    return NotFound("Payment record not found.");

                // Find or create payment method type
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
                dbPayment.PaymentDate = DateTime.Now;
                dbPayment.RazorpayPaymentId = payment.razorpay_payment_id;
                dbPayment.PaymentMethodId = paymentMethod.Id;

                await _context.SaveChangesAsync();

                // Activate subscription
                var subscription = await _context.Subscriptions
                    .FirstOrDefaultAsync(s => s.UserId == dbPayment.UserId && s.Status != Status.Active);

                if (subscription != null)
                {
                    subscription.Status = Status.Active;
                    subscription.StartDate = DateTime.Now;
                    subscription.EndDate = DateTime.Now.AddMonths(1);
                    await _context.SaveChangesAsync();
                }

                return Ok(new { message = "Payment verified and subscription activated." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Payment verification failed", error = ex.Message });
            }
        }
    }
}
