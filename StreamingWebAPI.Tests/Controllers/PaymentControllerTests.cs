using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using StreamingWebAPI.Controllers;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.PaymentDTOS;
using StreamingWebAPI.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace StreamingWebAPI.Tests.Controllers
{
    [TestFixture]
    public class PaymentControllerTests
    {
        private Mock<ILogger<PaymentController>> _mockLogger;
        private Mock<IPaymentRepository> _mockPaymentRepo;
        private IConfiguration _config;
        private PaymentController _controller;

        [SetUp]
        public void Setup()
        {
            _mockLogger = new Mock<ILogger<PaymentController>>();
            _mockPaymentRepo = new Mock<IPaymentRepository>();

            var inMemorySettings = new Dictionary<string, string>
        {
            {"Razorpay:key", "test_key"},
            {"Razorpay:secretKey", "test_secret"}
        };

            _config = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();

            _controller = new PaymentController(_config, null, _mockLogger.Object, _mockPaymentRepo.Object);
        }

        [Test]
        public async Task CreateOrder_ValidRequest_ReturnsOkObjectResult()
        {
            // Arrange
            var paymentDto = new PaymentCreateDTO
            {
                UserId = "user1",
                Amount = 100,
                PlanId = 1
            };

            var expectedResult = new
            {
                orderId = "order_test",
                amount = 10000,
                currency = "INR",
                paymentId = 10
            };

            _mockPaymentRepo.Setup(r => r.CreatePaymentAsync(paymentDto))
                            .ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.CreateOrder(paymentDto);

            // Assert
            Assert.That(result, Is.TypeOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.That(okResult!.StatusCode, Is.EqualTo(200));
            Assert.That(okResult.Value, Is.EqualTo(expectedResult));
        }

        [Test]
        public async Task CreateOrder_ExceptionThrown_ReturnsBadRequest()
        {
            // Arrange
            var paymentDto = new PaymentCreateDTO
            {
                UserId = "user1",
                Amount = 100,
                PlanId = 1
            };

            _mockPaymentRepo.Setup(r => r.CreatePaymentAsync(paymentDto))
                            .ThrowsAsync(new Exception("Payment failed"));

            // Act
            var result = await _controller.CreateOrder(paymentDto);

            // Assert
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
            var badResult = result as BadRequestObjectResult;
            Assert.That(badResult!.StatusCode, Is.EqualTo(400));
            Assert.That(badResult.Value.ToString(), Does.Contain("Failed to create payment order"));
        }

        [Test]
        public async Task CreateOrder_NullInput_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.CreateOrder(null);

            // Assert
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
            var badRequest = result as BadRequestObjectResult;
            Assert.That(badRequest!.StatusCode, Is.EqualTo(400));
        }


        [Test]
        public async Task VerifyPayment_ValidRequest_ReturnsOkObjectResult()
        {
            // Arrange
            var payment = new RazorpayPaymentResponse
            {
                razorpay_order_id = "order_123",
                razorpay_payment_id = "pay_456",
                razorpay_signature = "signature_789"
            };

            var expectedResponse = new { message = "Payment verified and subscription activated." };

            _mockPaymentRepo.Setup(r => r.Verification(payment))
                            .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.VerifyPayment(payment);

            // Assert
            Assert.That(result, Is.TypeOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.That(okResult!.Value, Is.EqualTo(expectedResponse));
        }

        [Test]
        public async Task VerifyPayment_ExceptionThrown_ReturnsBadRequest()
        {
            // Arrange
            var payment = new RazorpayPaymentResponse
            {
                razorpay_order_id = "invalid_order",
                razorpay_payment_id = "invalid_pay",
                razorpay_signature = "invalid_sig"
            };

            _mockPaymentRepo.Setup(r => r.Verification(payment))
                            .ThrowsAsync(new Exception("Invalid Signature"));

            // Act
            var result = await _controller.VerifyPayment(payment);

            // Assert
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
            var badResult = result as BadRequestObjectResult;
            Assert.That(badResult!.StatusCode, Is.EqualTo(400));
            Assert.That(badResult.Value.ToString(), Does.Contain("Failed to verify payment"));
        }

        [Test]
        public async Task VerifyPayment_NullInput_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.VerifyPayment(null);

            // Assert
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
            var badRequest = result as BadRequestObjectResult;
            Assert.That(badRequest!.StatusCode, Is.EqualTo(400));
        }

        [Test]
        public async Task VerifyPayment_MissingSignature_ReturnsBadRequest()
        {
            // Arrange
            var payment = new RazorpayPaymentResponse
            {
                razorpay_order_id = "order_123",
                razorpay_payment_id = "pay_456",
                razorpay_signature = null
            };

            _mockPaymentRepo.Setup(r => r.Verification(payment))
                .ThrowsAsync(new Exception("Missing Signature"));

            // Act
            var result = await _controller.VerifyPayment(payment);

            // Assert
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
            var badResult = result as BadRequestObjectResult;
            Assert.That(badResult!.StatusCode, Is.EqualTo(400));
            Assert.That(badResult.Value.ToString(), Does.Contain("Failed to verify payment"));
        }

    }


}
