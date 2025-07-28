using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using StreamingWebAPI.Controllers;
using StreamingWebAPI.Data;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.SupportServiceDTOS;
using StreamingWebAPI.Repository.IRepository;
using System.Linq.Expressions;
using System.Net;

namespace StreamingWebAPI.Tests.Controllers
{
    [TestFixture]
    public class SupportServiceControllerTests :IDisposable
    {
        private SupportServiceController _controller;
        private Mock<ILogger<SupportServiceController>> _loggerMock;
        private Mock<IMapper> _mapperMock;
        private Mock<IVerificationRepository> _verificationRepositoryMock;
        private Mock<IApplicationUserRepository> _userRepositoryMock;
        private Mock<DbSet<SupportService>> _supportServicesDbSetMock;
        private ApplicationDbContext _dbContext;
        private bool _disposed = false;

        [SetUp]
        public void Setup()
        {
            _loggerMock = new Mock<ILogger<SupportServiceController>>();
            _mapperMock = new Mock<IMapper>();
            _verificationRepositoryMock = new Mock<IVerificationRepository>();
            _userRepositoryMock = new Mock<IApplicationUserRepository>();

            // Create options for DbContext
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase")
                .Options;

            // Create mock DbContext
            _dbContext = new ApplicationDbContext(options);

            // Setup mock DbSet for SupportServices
            _supportServicesDbSetMock = new Mock<DbSet<SupportService>>();
            _dbContext.SupportServices = _supportServicesDbSetMock.Object;

            _controller = new SupportServiceController(
                _loggerMock.Object,
                _mapperMock.Object,
                _verificationRepositoryMock.Object,
                _userRepositoryMock.Object,
                _dbContext
            );
        }
        [TearDown]
        public void TearDown()
        {
            Dispose();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _dbContext?.Dispose();
                }
                _disposed = true;
            }
        }




        [Test]
        public async Task SendEmail_WithInvalidModelState_ReturnsBadRequest()
        {
            // Arrange
            var dto = new SupportServiceCreateDTO
            {
                Email = "test@example.com",
                Message = "Test message",
                FirstName = "Test",
                LastName = "User",
                UserId = "1"
            };
            _controller.ModelState.AddModelError("Email", "Email is required");

            // Act
            var result = await _controller.SendEmail(dto);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = (BadRequestObjectResult)result.Result;
            var apiResponse = badRequestResult.Value as ApiResponse;

            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task SendEmail_WithNonExistentUser_ReturnsNotFound()
        {
            // Arrange
            var dto = new SupportServiceCreateDTO
            {
                Email = "nonexistent@example.com",
                FirstName = "Test",
                LastName = "User",
                Message = "Test message",
                UserId = "1"
            };

            _userRepositoryMock.Setup(x => x.GetAsync(
                It.IsAny<Expression<Func<ApplicationUser, bool>>>(),
                It.IsAny<bool>(), null))
                .ReturnsAsync((ApplicationUser)null);

            // Act
            var result = await _controller.SendEmail(dto);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
            var notFoundResult = (NotFoundObjectResult)result.Result;
            var apiResponse = notFoundResult.Value as ApiResponse;

            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(apiResponse.ErrorMessages, Does.Contain("User not found with the email"));
        }

        [Test]
        public async Task SendEmail_WhenExceptionOccurs_ReturnsInternalServerError()
        {
            // Arrange
            var dto = new SupportServiceCreateDTO
            {
                Email = "test@example.com",
                FirstName = "Test",
                LastName = "User",
                Message = "Test message",
                UserId = "1"
            };

            var user = new ApplicationUser
            {
                Id = "1",
                Email = "test@example.com",
                FirstName = "Test",
                LastName = "User"
            };

            _userRepositoryMock.Setup(x => x.GetAsync(
                It.IsAny<Expression<Func<ApplicationUser, bool>>>(),
                It.IsAny<bool>(), null))
                .ReturnsAsync(user);

            _mapperMock.Setup(x => x.Map<SupportService>(dto))
                .Throws(new Exception("Test exception"));

            // Act
            var result = await _controller.SendEmail(dto);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<ObjectResult>());
            var objectResult = (ObjectResult)result.Result;
            Assert.That(objectResult.StatusCode, Is.EqualTo(StatusCodes.Status500InternalServerError));

            var apiResponse = objectResult.Value as ApiResponse;
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
            Assert.That(apiResponse.ErrorMessages, Does.Contain("Test exception"));
        }

        [Test]
        public async Task SendEmail_WithValidDto_LogsInformation()
        {
            // Arrange
            var dto = new SupportServiceCreateDTO
            {
                Email = "test@example.com",
                FirstName = "Test",
                LastName = "User",
                Message = "Test message",
                UserId = "1"
            };

            var user = new ApplicationUser
            {
                Id = "1",
                Email = "test@example.com",
                FirstName = "Test",
                LastName = "User"
            };

            _userRepositoryMock.Setup(x => x.GetAsync(
                It.IsAny<Expression<Func<ApplicationUser, bool>>>(),
                It.IsAny<bool>(), null))
                .ReturnsAsync(user);

            // Act
            await _controller.SendEmail(dto);

            // Assert
            _loggerMock.Verify(
                x => x.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains($"The Send Email is called {dto.UserId}")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

        [Test]
        public async Task SendEmail_WhenExceptionOccurs_LogsError()
        {
            // Arrange
            var dto = new SupportServiceCreateDTO
            {
                Email = "test@example.com",
                FirstName = "Test",
                LastName = "User",
                Message = "Test message",
                UserId = "1"
            };

            var user = new ApplicationUser
            {
                Id = "1",
                Email = "test@example.com",
                FirstName = "Test",
                LastName = "User"
            };

            _userRepositoryMock.Setup(x => x.GetAsync(
                It.IsAny<Expression<Func<ApplicationUser, bool>>>(),
                It.IsAny<bool>(), null))
                .ReturnsAsync(user);

            _mapperMock.Setup(x => x.Map<SupportService>(dto))
                .Throws(new Exception("Test exception"));

            // Act
            await _controller.SendEmail(dto);

            // Assert
            _loggerMock.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Test exception")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }
    }
}