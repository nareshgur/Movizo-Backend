using Microsoft.AspNetCore.Authorization;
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

namespace StreamingWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IConfiguration _iconfig;
        private readonly ApplicationDbContext _context;
        private readonly ILogger _logger;
        private IPaymentRepository _paymentRepository;

        public PaymentController(IConfiguration iconfig, ApplicationDbContext context,ILogger logger,IPaymentRepository paymentRepo)
        {
            _iconfig = iconfig;
            _logger = logger;
            _context = context;
            _paymentRepository = paymentRepo;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] PaymentCreateDTO paymentDto)
        {
            if (paymentDto == null)
            {
                _logger.LogWarning("CreateOrder called with null paymentDto");
                return BadRequest(new { message = "Payment request is null" });
            }
            _logger.LogInformation("The payment controller is called ");
            try
            {
                var result = await _paymentRepository.CreatePaymentAsync(paymentDto);
                return Ok(result);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating payment order for user {UserId}", paymentDto.UserId);
                return BadRequest(new { message = "Failed to create payment order", error = ex.Message });
            }

        }

        [HttpPost("verify-payment")]
            public async Task<IActionResult> VerifyPayment([FromBody] RazorpayPaymentResponse payment)
            {
            if (payment == null)
            {
                _logger.LogWarning("VerifyPayment called with null RazorpayPaymentResponse");
                return BadRequest(new { message = "Payment verification payload is null" });
            }
            try
                {
                    var result = await _paymentRepository.Verification(payment);
                    return Ok(result);
                } catch (Exception ex)
                {
                    _logger.LogError(ex, "Error verifying payment for order {OrderId}", payment.razorpay_order_id);
                    return BadRequest(new { message = "Failed to verify payment", error = ex.Message });
                }
            }
    }
}
