using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using StreamingWebAPI.Controllers;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.VerificationDTOS;
using StreamingWebAPI.Repository.IRepository;
using System;
using System.IO;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace StreamingWebAPI.Tests.Controllers
{
    [TestFixture]
    public class VerificationControllerTests
    {
        private Mock<IVerificationRepository> _mockVerificationRepo;
        private Mock<IApplicationUserRepository> _mockUserRepo;
        private Mock<ILogger<VerificationController>> _mockLogger;
        private Mock<IMapper> _mockMapper;
        private VerificationController _controller;

        [SetUp]
        public void Setup()
        {
            _mockVerificationRepo = new Mock<IVerificationRepository>();
            _mockUserRepo = new Mock<IApplicationUserRepository>();
            _mockLogger = new Mock<ILogger<VerificationController>>();
            _mockMapper = new Mock<IMapper>();

            _controller = new VerificationController(
                _mockVerificationRepo.Object,
                _mockUserRepo.Object,
                _mockLogger.Object,
                _mockMapper.Object
            );

            // Setup mock HttpContext to support Request.Body reading
            var context = new DefaultHttpContext();
            context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes("{\"Email\":\"test@example.com\"}"));
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = context
            };
        }

        private static ApiResponse GetApiResponseFromActionResult<T>(ActionResult<T> actionResult)
        {
            if (actionResult?.Result is ObjectResult objectResult && objectResult.Value is ApiResponse apiResponse)
                return apiResponse;

            return actionResult.Value as ApiResponse;
        }

        #region SendOtp Tests

        [Test]
        public async Task SendOtp_WhenNoIdOrEmailProvided_ReturnsBadRequest()
        {
            var request = new SendOtpRequest { Id = null, Email = null };

            var result = await _controller.SendOtp(request);

            var apiResponse = GetApiResponseFromActionResult(result);
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.ErrorMessages, Contains.Item("No Id or Email provided to send OTP."));
        }

        [Test]
        public async Task SendOtp_WhenUserNotFound_ReturnsBadRequest()
        {
            var request = new SendOtpRequest { Email = "test@example.com" };
            _mockUserRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null))
                         .ReturnsAsync((ApplicationUser)null);

            var result = await _controller.SendOtp(request);

            var apiResponse = GetApiResponseFromActionResult(result);
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.ErrorMessages, Contains.Item("User not found."));
        }

        [Test]
        public async Task SendOtp_WhenValidOtpExists_ReturnsBadRequest()
        {
            var request = new SendOtpRequest { Email = "test@example.com" };
            var user = new ApplicationUser { Id = "1", Email = "test@example.com", FirstName = "Test" };
            var existingOtp = new Verification { userId = "1", ExpiresAt = DateTime.Now.AddMinutes(1) };

            _mockUserRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null))
                         .ReturnsAsync(user);
            _mockVerificationRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<Verification, bool>>>(), false, null))
                                 .ReturnsAsync(existingOtp);

            var result = await _controller.SendOtp(request);

            var apiResponse = GetApiResponseFromActionResult(result);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.ErrorMessages, Contains.Item("An OTP has already been sent. Please wait before requesting a new one."));
        }

        [Test]
        public async Task SendOtp_WhenExpiredOtpExists_DeletesOldOtpAndSendsNew()
        {
            var request = new SendOtpRequest { Email = "test@example.com" };
            var user = new ApplicationUser { Id = "1", Email = "test@example.com", FirstName = "Test" };
            var expiredOtp = new Verification { userId = "1", ExpiresAt = DateTime.Now.AddMinutes(-1) };
            var newOtp = new Verification { userId = "1", otp = "123456" };

            _mockUserRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null)).ReturnsAsync(user);
            _mockVerificationRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<Verification, bool>>>(), false, null)).ReturnsAsync(expiredOtp);
            _mockVerificationRepo.Setup(x => x.GenerateOtp(user.Id)).ReturnsAsync(newOtp);

            var result = await _controller.SendOtp(request);

            _mockVerificationRepo.Verify(x => x.DeleteAsync(expiredOtp), Times.Once);
            _mockVerificationRepo.Verify(x => x.GenerateOtp(user.Id), Times.Once);
            _mockVerificationRepo.Verify(x => x.SendOtpViaMail(user.Email, user.FirstName, newOtp.otp), Times.Once);

            var apiResponse = GetApiResponseFromActionResult(result);
            Assert.That(apiResponse.IsSuccess, Is.True);
        }

        [Test]
        public async Task SendOtp_WhenNoExistingOtp_SendsNewOtp()
        {
            var request = new SendOtpRequest { Email = "test@example.com" };
            var user = new ApplicationUser { Id = "1", Email = "test@example.com", FirstName = "Test" };
            var newOtp = new Verification { userId = "1", otp = "123456" };

            _mockUserRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null)).ReturnsAsync(user);
            _mockVerificationRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<Verification, bool>>>(), false, null)).ReturnsAsync((Verification)null);
            _mockVerificationRepo.Setup(x => x.GenerateOtp(user.Id)).ReturnsAsync(newOtp);

            var result = await _controller.SendOtp(request);

            _mockVerificationRepo.Verify(x => x.GenerateOtp(user.Id), Times.Once);
            _mockVerificationRepo.Verify(x => x.SendOtpViaMail(user.Email, user.FirstName, newOtp.otp), Times.Once);

            var apiResponse = GetApiResponseFromActionResult(result);
            Assert.That(apiResponse.IsSuccess, Is.True);
        }

        [Test]
        public async Task SendOtp_WhenExceptionThrown_ReturnsInternalServerError()
        {
            var request = new SendOtpRequest { Email = "test@example.com" };
            _mockUserRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null))
                         .ThrowsAsync(new Exception("Test exception"));

            var result = await _controller.SendOtp(request);

            var apiResponse = GetApiResponseFromActionResult(result);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.ErrorMessages, Contains.Item("Test exception"));
        }

        #endregion

        #region VerifyOtp Tests

        [Test]
        public async Task VerifyOtp_WhenUserIdIsNull_ReturnsBadRequest()
        {
            var request = new VerificationCreateDTO { userId = null, otp = "123456" };

            var result = await _controller.VerifyOtp(request);

            var apiResponse = GetApiResponseFromActionResult(result);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.ErrorMessages, Contains.Item("Invalid data to verify the otp"));
        }

        [Test]
        public async Task VerifyOtp_WhenUserNotFound_ReturnsBadRequest()
        {
            var request = new VerificationCreateDTO { userId = "1", otp = "123456" };
            _mockUserRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null)).ReturnsAsync((ApplicationUser)null);

            var result = await _controller.VerifyOtp(request);

            var apiResponse = GetApiResponseFromActionResult(result);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.ErrorMessages, Contains.Item("User Not Found"));
        }

        [Test]
        public async Task VerifyOtp_WhenOtpNotFound_ReturnsBadRequest()
        {
            var request = new VerificationCreateDTO { userId = "1", otp = "123456" };
            var user = new ApplicationUser { Id = "1" };

            _mockUserRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null)).ReturnsAsync(user);
            _mockVerificationRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<Verification, bool>>>(), false, null)).ReturnsAsync((Verification)null);

            var result = await _controller.VerifyOtp(request);

            var apiResponse = GetApiResponseFromActionResult(result);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.ErrorMessages, Contains.Item("Otp details not found"));
        }

        [Test]
        public async Task VerifyOtp_WhenOtpExpired_ReturnsBadRequestAndDeletesOtp()
        {
            var request = new VerificationCreateDTO { userId = "1", otp = "123456" };
            var user = new ApplicationUser { Id = "1" };
            var expiredOtp = new Verification { userId = "1", ExpiresAt = DateTime.Now.AddMinutes(-1) };

            _mockUserRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null)).ReturnsAsync(user);
            _mockVerificationRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<Verification, bool>>>(), false, null)).ReturnsAsync(expiredOtp);

            var result = await _controller.VerifyOtp(request);

            _mockVerificationRepo.Verify(x => x.DeleteAsync(expiredOtp), Times.Once);

            var apiResponse = GetApiResponseFromActionResult(result);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.ErrorMessages, Contains.Item("Otp Expired request a new otp"));
        }

        [Test]
        public async Task VerifyOtp_WhenOtpIsInvalid_ReturnsBadRequest()
        {
            var request = new VerificationCreateDTO { userId = "1", otp = "wrong" };
            var user = new ApplicationUser { Id = "1" };
            var otp = new Verification { userId = "1", otp = "hashed", salt = "salt", ExpiresAt = DateTime.Now.AddMinutes(1) };

            _mockUserRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null)).ReturnsAsync(user);
            _mockVerificationRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<Verification, bool>>>(), false, null)).ReturnsAsync(otp);
            _mockVerificationRepo.Setup(x => x.VerifyOtp("wrong", otp.otp, otp.salt)).ReturnsAsync(false);

            var result = await _controller.VerifyOtp(request);

            var apiResponse = GetApiResponseFromActionResult(result);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.ErrorMessages, Contains.Item("Please Enter Valid Otp"));
        }

        [Test]
        public async Task VerifyOtp_WhenOtpIsValid_ReturnsOkAndUpdatesUser()
        {
            var request = new VerificationCreateDTO { userId = "1", otp = "123456" };
            var user = new ApplicationUser { Id = "1", IsVerified = false };
            var otp = new Verification { userId = "1", otp = "hashed", salt = "salt", ExpiresAt = DateTime.Now.AddMinutes(1) };
            var updatedUser = new ApplicationUser { Id = "1", IsVerified = true };

            _mockUserRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null)).ReturnsAsync(user);
            _mockVerificationRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<Verification, bool>>>(), false, null)).ReturnsAsync(otp);
            _mockVerificationRepo.Setup(x => x.VerifyOtp(request.otp, otp.otp, otp.salt)).ReturnsAsync(true);
            _mockUserRepo.Setup(x => x.UpdateUser(It.IsAny<ApplicationUser>())).ReturnsAsync(updatedUser);

            var result = await _controller.VerifyOtp(request);

            var apiResponse = GetApiResponseFromActionResult(result);
            Assert.That(apiResponse.IsSuccess, Is.True);
            Assert.That((apiResponse.Result as dynamic)?.UserId, Is.EqualTo("1"));
        }

        [Test]
        public async Task VerifyOtp_WhenExceptionThrown_ReturnsInternalServerError()
        {
            var request = new VerificationCreateDTO { userId = "1", otp = "123456" };
            _mockUserRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null)).ThrowsAsync(new Exception("Test exception"));

            var result = await _controller.VerifyOtp(request);

            var apiResponse = GetApiResponseFromActionResult(result);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.ErrorMessages, Contains.Item("Test exception"));
        }

        #endregion
    }
}
