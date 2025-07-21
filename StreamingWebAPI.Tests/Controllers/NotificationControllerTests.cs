using System.Linq.Expressions;
using System.Net;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using StreamingWebAPI.Controllers;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.NotificationDTOS;
using StreamingWebAPI.Repository;
using StreamingWebAPI.Repository.IRepository;

namespace StreamingWebAPI.Tests.Controllers
{
    [TestFixture]
    public class NotificationControllerTests
    {
        private Mock<INotificationRepository> _mockNotificationRepo;
        private Mock<IMapper> _mockMapper;
        private Mock<ILogger<NotificationController>> _mockLogger;
        private Mock<UserManager<ApplicationUser>> _mockUserManager;
        private Mock<IVerificationRepository> _mockVerificationRepo;
        private NotificationController _controller;

        [SetUp]
        public void Setup()
        {
            _mockNotificationRepo = new Mock<INotificationRepository>();
            _mockMapper = new Mock<IMapper>();
            _mockLogger = new Mock<ILogger<NotificationController>>();

            var store = new Mock<IUserStore<ApplicationUser>>();
            _mockUserManager = new Mock<UserManager<ApplicationUser>>(store.Object, null, null, null, null, null, null, null, null);
            _mockVerificationRepo = new Mock<IVerificationRepository>();

            _controller = new NotificationController(
                _mockNotificationRepo.Object,
                _mockMapper.Object,
                _mockLogger.Object,
                _mockUserManager.Object,
                _mockVerificationRepo.Object
            );
        }

        [Test]
        public async Task GetAllNotifications_ReturnsAllNotifications()
        {
            var notifications = new List<Notification> { new Notification(), new Notification() };
            var dtos = new List<NotificationDTO> { new NotificationDTO(), new NotificationDTO() };

            _mockNotificationRepo.Setup(r => r.GetAllAsync(null, 1, 10, "User,Content")).ReturnsAsync(notifications);
            _mockMapper.Setup(m => m.Map<List<NotificationDTO>>(notifications)).Returns(dtos);

            var result = await _controller.GetAllNotifications();

            Assert.That(result, Is.TypeOf<ObjectResult>());
            var response = (result as ObjectResult)?.Value as ApiResponse;
            Assert.That(response, Is.Not.Null);
            Assert.That(response.Result, Is.InstanceOf<List<NotificationDTO>>());
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task GetAllNotifications_ReturnsInternalServerError_WhenExceptionThrown()
        {
            _mockNotificationRepo.Setup(r => r.GetAllAsync(null, 1, 10, "User,Content"))
                .ThrowsAsync(new Exception("Database error"));

            var result = await _controller.GetAllNotifications() as ObjectResult;

            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.InternalServerError));
            var response = result.Value as ApiResponse;
            Assert.That(response.IsSuccess, Is.False);
            Assert.That(response.ErrorMessages[0], Does.Contain("Database error"));
        }

        [Test]
        public async Task GetUserNotifications_ReturnsUserNotifications()
        {
            string userId = "user1";
            var notifications = new List<Notification> { new Notification { UserId = userId } };
            var dtos = new List<NotificationDTO> { new NotificationDTO() };

            _mockNotificationRepo.Setup(r => r.GetAllAsync(It.IsAny<Expression<Func<Notification, bool>>>(), 0, 5, "Content"))
                .ReturnsAsync(notifications);
            _mockMapper.Setup(m => m.Map<List<NotificationDTO>>(notifications)).Returns(dtos);

            var result = await _controller.GetUserNotifications(userId) as ObjectResult;
            var response = result.Value as ApiResponse;

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Result, Is.InstanceOf<List<NotificationDTO>>());
        }

        [Test]
        public async Task GetUserNotifications_ReturnsInternalServerError_WhenExceptionThrown()
        {
            // Arrange
            string userId = "user123";
            _mockNotificationRepo
                .Setup(r => r.GetAllAsync(It.IsAny<Expression<Func<Notification, bool>>>(), 0, 5, "Content"))
                .ThrowsAsync(new Exception("Unexpected failure"));

            // Act
            var result = await _controller.GetUserNotifications(userId) as ObjectResult;

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.InternalServerError));

            var response = result.Value as ApiResponse;
            Assert.That(response.IsSuccess, Is.False);
            Assert.That(response.ErrorMessages[0], Does.Contain("Unexpected failure"));
        }


        [Test]
        public async Task GetNotification_ReturnsNotFound_WhenNotificationDoesNotExist()
        {
            // Arrange
            int notificationId = 1;
            _mockNotificationRepo.Setup(r => r.GetAsync(n => n.Id == notificationId, true, "Content,User"))
                .ReturnsAsync((Notification)null);

            // Act
            var result = await _controller.GetNotification(notificationId) as NotFoundObjectResult;

            // Assert
            Assert.That(result, Is.Not.Null);
            var response = result.Value as ApiResponse;
            Assert.That(response, Is.Not.Null);
            Assert.That(response.IsSuccess, Is.False);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(response.ErrorMessages, Has.Count.GreaterThan(0));
        }

        [Test]
        public async Task GetNotification_ReturnsNotification_WhenExists()
        {
            // Arrange
            var notification = new Notification { Id = 1 };
            var dto = new NotificationDTO { Id = 1 };

            _mockNotificationRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Notification, bool>>>(), true, "Content,User"))
                .ReturnsAsync(notification);

            _mockMapper.Setup(m => m.Map<NotificationDTO>(notification)).Returns(dto);

            // Act
            var result = await _controller.GetNotification(1) as ObjectResult;

            // Assert
            Assert.That(result, Is.Not.Null);
            var response = result.Value as ApiResponse;
            Assert.That(response, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Result, Is.TypeOf<NotificationDTO>());
        }

        [Test]
        public async Task GetNotification_ReturnsInternalServerError_WhenExceptionThrown()
        {
            _mockNotificationRepo
                .Setup(r => r.GetAsync(It.IsAny<Expression<Func<Notification, bool>>>(), true, "Content,User"))
                .ThrowsAsync(new Exception("Something went wrong"));

            var result = await _controller.GetNotification(1) as ObjectResult;

            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.InternalServerError));
            var response = result.Value as ApiResponse;
            Assert.That(response.IsSuccess, Is.False);
            Assert.That(response.ErrorMessages[0], Does.Contain("Something went wrong"));
        }


        [Test]
        public async Task CreateNotification_ReturnsBadRequest_WhenDtoIsNull()
        {
            // Act
            var result = await _controller.CreateNotification(null) as BadRequestObjectResult;

            // Assert
            Assert.That(result, Is.Not.Null);
            var response = result.Value as ApiResponse;
            Assert.That(response.IsSuccess, Is.False);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.ErrorMessages, Has.Count.GreaterThan(0));
        }

        [Test]
        public async Task CreateNotification_ReturnsNotFound_WhenUserNotExists()
        {
            // Arrange
            var dto = new NotificationCreateDTO { UserId = "user123" };
            var mapped = new Notification { UserId = "user123" };

            _mockMapper.Setup(m => m.Map<Notification>(dto)).Returns(mapped);
            _mockUserManager.Setup(m => m.FindByIdAsync("user123")).ReturnsAsync((ApplicationUser)null);

            // Act
            var result = await _controller.CreateNotification(dto) as NotFoundObjectResult;

            // Assert
            Assert.That(result, Is.Not.Null);
            var response = result.Value as ApiResponse;
            Assert.That(response.IsSuccess, Is.False);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test]
        public async Task CreateNotification_ReturnsCreated_WhenSuccessful()
        {
            // Arrange
            var dto = new NotificationCreateDTO { UserId = "user1" };
            var user = new ApplicationUser { Id = "user1", Email = "test@email.com", FirstName = "asdfgg", IsVerified = true };
            var mapped = new Notification { UserId = "user1", User = user };
            var created = new Notification { Id = 1, UserId = "user1", User = user };
            var resultDto = new NotificationDTO { Id = 1, Email = "test@email.com" };

            _mockMapper.Setup(m => m.Map<Notification>(dto)).Returns(mapped);
            _mockUserManager.Setup(m => m.FindByIdAsync("user1")).ReturnsAsync(user);
            _mockNotificationRepo.Setup(r => r.CreateAsync(mapped)).ReturnsAsync(created);
            _mockMapper.Setup(m => m.Map<NotificationDTO>(created)).Returns(resultDto);

            // Act
            var result = await _controller.CreateNotification(dto) as CreatedAtActionResult;

            // Assert
            Assert.That(result, Is.Not.Null);
            var response = result.Value as ApiResponse;
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(response.Result, Is.TypeOf<NotificationDTO>());
        }

        [Test]
        public async Task CreateNotification_ReturnsBadRequest_WhenUserNotVerified()
        {
            var dto = new NotificationCreateDTO { UserId = "user1" };
            var user = new ApplicationUser { Id = "user1", Email = "test@email.com", IsVerified = false };
            var mapped = new Notification { UserId = "user1", User = user };

            _mockMapper.Setup(m => m.Map<Notification>(dto)).Returns(mapped);
            _mockUserManager.Setup(m => m.FindByIdAsync("user1")).ReturnsAsync(user);

            var result = await _controller.CreateNotification(dto) as BadRequestObjectResult;
            var response = result.Value as ApiResponse;

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.ErrorMessages[0], Does.Contain("not verified"));
        }

        [Test]
        public async Task CreateNotification_ReturnsInternalServerError_WhenExceptionThrown()
        {
            var dto = new NotificationCreateDTO { UserId = "user1" };
            _mockMapper.Setup(m => m.Map<Notification>(dto)).Throws(new Exception("Mapping failed"));

            var result = await _controller.CreateNotification(dto) as ObjectResult;

            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.InternalServerError));
            var response = result.Value as ApiResponse;
            Assert.That(response.IsSuccess, Is.False);
            Assert.That(response.ErrorMessages[0], Does.Contain("Mapping failed"));
        }

        [Test]
        public async Task MarkAsRead_ReturnsNotFound_WhenNotificationMissing()
        {
            _mockNotificationRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Notification, bool>>>(), true, null))
                .ReturnsAsync((Notification)null);

            var result = await _controller.MarkAsRead(1) as NotFoundObjectResult;

            Assert.That(result, Is.Not.Null);
            var response = result.Value as ApiResponse;
            Assert.That(response.IsSuccess, Is.False);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test]
        public async Task MarkAsRead_ReturnsNoContent_WhenSuccessful()
        {
            var notification = new Notification { Id = 1, IsRead = false };
            _mockNotificationRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Notification, bool>>>(), true, null))
                .ReturnsAsync(notification);

            var result = await _controller.MarkAsRead(1) as ObjectResult;
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.NoContent));
        }

        [Test]
        public async Task MarkAsRead_ReturnsInternalServerError_WhenExceptionThrown()
        {
            _mockNotificationRepo
                .Setup(r => r.GetAsync(It.IsAny<Expression<Func<Notification, bool>>>(), true, null))
                .ThrowsAsync(new Exception("Database crash"));

            var result = await _controller.MarkAsRead(1) as ObjectResult;

            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.InternalServerError));
            var response = result.Value as ApiResponse;
            Assert.That(response.IsSuccess, Is.False);
            Assert.That(response.ErrorMessages[0], Does.Contain("Database crash"));
        }

        [Test]
        public async Task DeleteNotification_ReturnsNotFound_WhenNotExists()
        {
            _mockNotificationRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Notification, bool>>>(), true, null))
                .ReturnsAsync((Notification)null);

            var result = await _controller.DeleteNotification(1) as NotFoundObjectResult;
            var response = result.Value as ApiResponse;

            Assert.That(response.IsSuccess, Is.False);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }


        [Test]
        public async Task DeleteNotification_ReturnsNoContent_WhenSuccessful()
        {
            var notification = new Notification { Id = 1 };
            _mockNotificationRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Notification, bool>>>(), true, null))
                .ReturnsAsync(notification);

            var result = await _controller.DeleteNotification(1) as ObjectResult;

            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.NoContent));
        }

        [Test]
        public async Task DeleteNotification_ReturnsInternalServerError_WhenExceptionThrown()
        {
            _mockNotificationRepo
                .Setup(r => r.GetAsync(It.IsAny<Expression<Func<Notification, bool>>>(), true, null))
                .ThrowsAsync(new Exception("Delete failed"));

            var result = await _controller.DeleteNotification(1) as ObjectResult;

            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.InternalServerError));
            var response = result.Value as ApiResponse;
            Assert.That(response.IsSuccess, Is.False);
            Assert.That(response.ErrorMessages[0], Does.Contain("Delete failed"));
        }

        [Test]
        public async Task GetUnreadNotifications_ReturnsUnreadNotifications()
        {
            var userId = "user1";
            var notifications = new List<Notification> { new Notification { UserId = userId, IsRead = false } };
            var dtos = new List<NotificationDTO> { new NotificationDTO() };

            _mockNotificationRepo.Setup(r => r.GetAllAsync(It.IsAny<Expression<Func<Notification, bool>>>(), 0, 5, "Content"))
                .ReturnsAsync(notifications);
            _mockMapper.Setup(m => m.Map<List<NotificationDTO>>(notifications)).Returns(dtos);

            var result = await _controller.GetUnreadNotifications(userId) as ObjectResult;
            var response = result.Value as ApiResponse;

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Result, Is.TypeOf<List<NotificationDTO>>());
        }

        [Test]
        public async Task GetUnreadNotifications_ReturnsInternalServerError_WhenExceptionThrown()
        {
            // Arrange
            string userId = "user123";
            _mockNotificationRepo
                .Setup(r => r.GetAllAsync(It.IsAny<Expression<Func<Notification, bool>>>(), 0, 5, "Content"))
                .ThrowsAsync(new Exception("Simulated failure"));

            // Act
            var result = await _controller.GetUnreadNotifications(userId) as ObjectResult;

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusCode, Is.EqualTo((int)HttpStatusCode.InternalServerError));

            var response = result.Value as ApiResponse;
            Assert.That(response.IsSuccess, Is.False);
            Assert.That(response.ErrorMessages, Is.Not.Empty);
            Assert.That(response.ErrorMessages[0], Does.Contain("Simulated failure"));
        }




    }
}
