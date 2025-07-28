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
using System.Linq.Expressions;
using System.Net;
using System.Text;
using System.Text.Json;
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
                _mockMapper.Object);

            var bodyStream = new MemoryStream(Encoding.UTF8.GetBytes("{}"));
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    Request = { Body = bodyStream }
                }
            };

        }


        [Test]
        public async Task SendOtp_WhenNoIdOrEmailProvided_ReturnsBadRequest()
        {
            // Arrange
            var request = new SendOtpRequest { Id = null, Email = null };

            // Act
            var result = await _controller.SendOtp(request);

            // Assert
            var objectResult = result.Result as ObjectResult;
            Assert.That(objectResult, Is.Not.Null);
            Assert.That(objectResult.StatusCode, Is.EqualTo(StatusCodes.Status400BadRequest));

            var apiResponse = objectResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.ErrorMessages, Contains.Item("No Id or Email provided to send OTP."));
        }

        [Test]
        public async Task SendOtp_WhenUserNotFound_ReturnsBadRequest()
        {
            // Arrange
            var request = new SendOtpRequest { Email = "test@example.com" };
            _mockUserRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), It.IsAny<bool>(), null))
                .ReturnsAsync((ApplicationUser)null);

            // Act
            var result = await _controller.SendOtp(request);

            // Assert
            var objectResult = result.Result as ObjectResult;
            Assert.That(objectResult, Is.Not.Null);
            Assert.That(objectResult.StatusCode, Is.EqualTo(StatusCodes.Status400BadRequest));

            var apiResponse = objectResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(apiResponse.ErrorMessages, Contains.Item("User not found."));
        }

        [Test]
        public async Task SendOtp_WhenValidOtpExists_ReturnsBadRequest()
        {
            // Arrange
            var request = new SendOtpRequest { Email = "test@example.com" };
            var user = new ApplicationUser { Id = "1", Email = "test@example.com", FirstName = "Test" };
            var existingOtp = new Verification { userId = "1", ExpiresAt = DateTime.Now.AddMinutes(5) };

            _mockUserRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), It.IsAny<bool>(), null))
                .ReturnsAsync(user);
            _mockVerificationRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<Verification, bool>>>(), It.IsAny<bool>(), null))
                .ReturnsAsync(existingOtp);

            // Act
            var result = await _controller.SendOtp(request);

            // Assert
            var objectResult = result.Result as ObjectResult;
            Assert.That(objectResult, Is.Not.Null);
            Assert.That(objectResult.StatusCode, Is.EqualTo(StatusCodes.Status400BadRequest));

            var apiResponse = objectResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(apiResponse.ErrorMessages, Contains.Item("An OTP has already been sent. Please wait before requesting a new one."));
        }

        [Test]
        public async Task SendOtp_WhenExpiredOtpExists_DeletesOldOtp()
        {
            // Arrange
            var request = new SendOtpRequest { Email = "test@example.com" };
            var user = new ApplicationUser { Id = "1", Email = "test@example.com", FirstName = "Test" };
            var expiredOtp = new Verification { userId = "1", ExpiresAt = DateTime.Now.AddMinutes(-5) };

            _mockUserRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), It.IsAny<bool>(), null))
                .ReturnsAsync(user);
            _mockVerificationRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<Verification, bool>>>(), It.IsAny<bool>(), null))
                .ReturnsAsync(expiredOtp);
            _mockVerificationRepo.Setup(x => x.GenerateOtp(user.Id))
                .ReturnsAsync(new Verification { userId = "1", otp = "123456" });

            // Act
            await _controller.SendOtp(request);

            // Assert
            _mockVerificationRepo.Verify(x => x.DeleteAsync(expiredOtp), Times.Once);
        }

        [Test]
        public async Task SendOtp_WhenValidRequest_SendsOtpAndReturnsSuccess()
        {
            // Arrange
            var request = new SendOtpRequest { Email = "test@example.com" };
            var user = new ApplicationUser { Id = "1", Email = "test@example.com", FirstName = "Test" };
            var newOtp = new Verification { userId = "1", otp = "123456" };

            _mockUserRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), It.IsAny<bool>(), null))
                .ReturnsAsync(user);
            _mockVerificationRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<Verification, bool>>>(), It.IsAny<bool>(), null))
                .ReturnsAsync((Verification)null);
            _mockVerificationRepo.Setup(x => x.GenerateOtp(user.Id))
                .ReturnsAsync(newOtp);

            // Act
            var result = await _controller.SendOtp(request);

            // Assert
            var objectResult = result.Result as ObjectResult;
            Assert.That(objectResult, Is.Not.Null);
            Assert.That(objectResult.StatusCode, Is.EqualTo(StatusCodes.Status200OK));

            var apiResponse = objectResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(apiResponse.IsSuccess, Is.True);

            _mockVerificationRepo.Verify(x => x.SendOtpViaMail(user.Email, user.FirstName, newOtp.otp), Times.Once);
        }

        [Test]
        public async Task SendOtp_WhenExceptionThrown_ReturnsInternalServerError()
        {
            // Arrange
            var request = new SendOtpRequest { Email = "test@example.com" };
            _mockUserRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), It.IsAny<bool>(), null))
                .ThrowsAsync(new Exception("Test exception"));

            // Act
            var result = await _controller.SendOtp(request);

            // Assert
            var objectResult = result.Result as ObjectResult;
            Assert.That(objectResult, Is.Not.Null);
            Assert.That(objectResult.StatusCode, Is.EqualTo(StatusCodes.Status500InternalServerError));

            var apiResponse = objectResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.ErrorMessages, Contains.Item("Test exception"));
        }


        [Test]
        public async Task VerifyOtp_WhenUserIdIsNull_ReturnsBadRequest()
        {
            // Arrange
            var request = new VerificationCreateDTO { userId = null, otp = "123456" };

            // Act
            var result = await _controller.VerifyOtp(request);

            // Assert
            var objectResult = result.Result as ObjectResult;
            Assert.That(objectResult, Is.Not.Null);
            Assert.That(objectResult.StatusCode, Is.EqualTo(StatusCodes.Status400BadRequest));

            var apiResponse = objectResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(apiResponse.ErrorMessages, Contains.Item("Invalid data to verify the otp"));
        }

        [Test]
        public async Task VerifyOtp_WhenUserNotFound_ReturnsBadRequest()
        {
            // Arrange
            var request = new VerificationCreateDTO { userId = "1", otp = "123456" };
            _mockUserRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), It.IsAny<bool>(), null))
                .ReturnsAsync((ApplicationUser)null);

            // Act
            var result = await _controller.VerifyOtp(request);

            // Assert
            var objectResult = result.Result as ObjectResult;
            Assert.That(objectResult, Is.Not.Null);
            Assert.That(objectResult.StatusCode, Is.EqualTo(StatusCodes.Status400BadRequest));

            var apiResponse = objectResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(apiResponse.ErrorMessages, Contains.Item("User Not Found"));
        }

        [Test]
        public async Task VerifyOtp_WhenOtpNotFound_ReturnsBadRequest()
        {
            // Arrange
            var request = new VerificationCreateDTO { userId = "1", otp = "123456" };
            var user = new ApplicationUser { Id = "1" };

            _mockUserRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), It.IsAny<bool>(), null))
                .ReturnsAsync(user);
            _mockVerificationRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<Verification, bool>>>(), It.IsAny<bool>(), null))
                .ReturnsAsync((Verification)null);

            // Act
            var result = await _controller.VerifyOtp(request);

            // Assert
            var objectResult = result.Result as ObjectResult;
            Assert.That(objectResult, Is.Not.Null);
            Assert.That(objectResult.StatusCode, Is.EqualTo(StatusCodes.Status400BadRequest));

            var apiResponse = objectResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(apiResponse.ErrorMessages, Contains.Item("Otp details not found"));
        }

        [Test]
        public async Task VerifyOtp_WhenOtpExpired_ReturnsBadRequest()
        {
            // Arrange
            var request = new VerificationCreateDTO { userId = "1", otp = "123456" };
            var user = new ApplicationUser { Id = "1" };
            var expiredOtp = new Verification { userId = "1", ExpiresAt = DateTime.Now.AddMinutes(-5) };

            _mockUserRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), It.IsAny<bool>(), null))
                .ReturnsAsync(user);
            _mockVerificationRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<Verification, bool>>>(), It.IsAny<bool>(), null))
                .ReturnsAsync(expiredOtp);

            // Act
            var result = await _controller.VerifyOtp(request);

            // Assert
            var objectResult = result.Result as ObjectResult;
            Assert.That(objectResult, Is.Not.Null);
            Assert.That(objectResult.StatusCode, Is.EqualTo(StatusCodes.Status400BadRequest));

            var apiResponse = objectResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(apiResponse.ErrorMessages, Contains.Item("Otp Expired request a new otp"));

            _mockVerificationRepo.Verify(x => x.DeleteAsync(expiredOtp), Times.Once);
        }

        [Test]
        public async Task VerifyOtp_WhenOtpInvalid_ReturnsBadRequest()
        {
            // Arrange
            var request = new VerificationCreateDTO { userId = "1", otp = "wrong" };
            var user = new ApplicationUser { Id = "1" };
            var verification = new Verification
            {
                userId = "1",
                otp = "hashedOtp",
                salt = "salt",
                ExpiresAt = DateTime.Now.AddMinutes(5)
            };

            _mockUserRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), It.IsAny<bool>(), null ))
                .ReturnsAsync(user);
            _mockVerificationRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<Verification, bool>>>(), It.IsAny<bool>(), null))
                .ReturnsAsync(verification);
            _mockVerificationRepo.Setup(x => x.VerifyOtp(request.otp, verification.otp, verification.salt))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.VerifyOtp(request);

            // Assert
            var objectResult = result.Result as ObjectResult;
            Assert.That(objectResult, Is.Not.Null);
            Assert.That(objectResult.StatusCode, Is.EqualTo(StatusCodes.Status400BadRequest));

            var apiResponse = objectResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(apiResponse.ErrorMessages, Contains.Item("Please Enter Valid Otp"));
        }

        [Test]
        public async Task VerifyOtp_WhenOtpValid_UpdatesUserAndReturnsSuccess()
        {
            // Arrange
            var request = new VerificationCreateDTO { userId = "1", otp = "123456" };
            var user = new ApplicationUser { Id = "1", IsVerified = false };
            var verification = new Verification
            {
                userId = "1",
                otp = "hashedOtp",
                salt = "salt",
                ExpiresAt = DateTime.Now.AddMinutes(5)
            };
            var updatedUser = new ApplicationUser { Id = "1", IsVerified = true };

            _mockUserRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), It.IsAny<bool>(), null))
                .ReturnsAsync(user);
            _mockVerificationRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<Verification, bool>>>(),It.IsAny<bool>(),null))
                .ReturnsAsync(verification);
            _mockVerificationRepo.Setup(x => x.VerifyOtp(request.otp, verification.otp, verification.salt))
                .ReturnsAsync(true);
            _mockUserRepo.Setup(x => x.UpdateUser(It.Is<ApplicationUser>(u => u.IsVerified)))
                .ReturnsAsync(updatedUser);

            // Act
            var result = await _controller.VerifyOtp(request);

            // Assert
            var objectResult = result.Result as ObjectResult;
            Assert.That(objectResult, Is.Not.Null);
            Assert.That(objectResult.StatusCode, Is.EqualTo(StatusCodes.Status200OK));

            var apiResponse = objectResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(apiResponse.IsSuccess, Is.True);
           
            var resultJson = JsonSerializer.Serialize(apiResponse.Result);
            var parsed = JsonDocument.Parse(resultJson);
            Assert.That(parsed.RootElement.GetProperty("UserId").GetString(), Is.EqualTo("1"));

            _mockVerificationRepo.Verify(x => x.DeleteAsync(verification), Times.Once);
            _mockUserRepo.Verify(x => x.UpdateUser(It.Is<ApplicationUser>(u => u.IsVerified)), Times.Once);
        }

        [Test]
        public async Task VerifyOtp_WhenExceptionThrown_ReturnsInternalServerError()
        {
            // Arrange
            var request = new VerificationCreateDTO { userId = "1", otp = "123456" };
            _mockUserRepo.Setup(x => x.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), It.IsAny<bool>(),null))
                .ThrowsAsync(new Exception("Test exception"));

            // Act
            var result = await _controller.VerifyOtp(request);

            // Assert
            var objectResult = result.Result as ObjectResult;
            Assert.That(objectResult, Is.Not.Null);
            Assert.That(objectResult.StatusCode, Is.EqualTo(StatusCodes.Status500InternalServerError));

            var apiResponse = objectResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.ErrorMessages, Contains.Item("Test exception"));
        }

        
    }
}