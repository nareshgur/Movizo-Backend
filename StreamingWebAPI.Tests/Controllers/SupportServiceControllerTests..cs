using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using StreamingWebAPI.Controllers;
using StreamingWebAPI.Data;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.SupportServiceDTOS;
using StreamingWebAPI.Repository.IRepository;
using System;
using System.Linq.Expressions;
using System.Net;
using System.Threading.Tasks;

namespace StreamingWebAPI.Tests.Controllers
{
    [TestFixture]
    public class SupportServiceControllerTests
    {
        private Mock<ILogger<SupportServiceController>> _loggerMock;
        private Mock<IMapper> _mapperMock;
        private Mock<IVerificationRepository> _verificationRepoMock;
        private Mock<IApplicationUserRepository> _userRepoMock;
        private Mock<ApplicationDbContext> _dbContextMock;
        private SupportServiceController _controller;

        [SetUp]
        public void Setup()
        {
            _loggerMock = new Mock<ILogger<SupportServiceController>>();
            _mapperMock = new Mock<IMapper>();
            _verificationRepoMock = new Mock<IVerificationRepository>();
            _userRepoMock = new Mock<IApplicationUserRepository>();
            _dbContextMock = new Mock<ApplicationDbContext>();

            // Minimal DbContext mock setup
            var mockSet = new Mock<Microsoft.EntityFrameworkCore.DbSet<SupportService>>();
            _dbContextMock.Setup(x => x.SupportServices).Returns(mockSet.Object);

            _controller = new SupportServiceController(
                _loggerMock.Object,
                _mapperMock.Object,
                _verificationRepoMock.Object,
                _userRepoMock.Object,
                _dbContextMock.Object
            );
        }

        [Test]
        public async Task SendEmail_WithInvalidModel_ReturnsBadRequest()
        {
            // Arrange
            _controller.ModelState.AddModelError("Error", "Model error");

            // Act
            var result = await _controller.SendEmail(null);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result.Result as BadRequestObjectResult;
            Assert.That(badRequestResult, Is.Not.Null);

            var apiResponse = badRequestResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(apiResponse.ErrorMessages, Contains.Item("Object cannot be null"));
        }

        [Test]
        public async Task SendEmail_WhenUserNotFound_ReturnsNotFound()
        {
            // Arrange
            var request = new SupportServiceCreateDTO
            {
                Email = "nonexistent@test.com",
                Message = "Test message",
                FirstName = "Test",
                LastName = "User",
                PhoneNumber = "1234567890",
                UserId = "user1"
            };

            _userRepoMock.Setup(x => x.GetAsync(
                It.IsAny<Expression<Func<ApplicationUser, bool>>>(),
                It.IsAny<bool>(),
                null))
                .ReturnsAsync((ApplicationUser)null);

            // Act
            var result = await _controller.SendEmail(request);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
            var notFoundResult = result.Result as NotFoundObjectResult;
            Assert.That(notFoundResult, Is.Not.Null);

            var apiResponse = notFoundResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(apiResponse.ErrorMessages, Contains.Item("User not found with the email"));
        }

        [Test]
        public async Task SendEmail_WithValidRequest_ReturnsSuccess()
        {
            // Arrange
            var request = new SupportServiceCreateDTO
            {
                Email = "test@test.com",
                FirstName = "Test",
                LastName = "User",
                Message = "Test message",
                PhoneNumber = "1234567890",
                UserId = "user1"
            };

            var user = new ApplicationUser
            {
                Id = "user1",
                Email = "test@test.com",
                FirstName = "Test"
            };

            var supportService = new SupportService
            {
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Message = request.Message,
                PhoneNumber = request.PhoneNumber,
                UserId = request.UserId
            };

            _userRepoMock.Setup(x => x.GetAsync(
                It.IsAny<Expression<Func<ApplicationUser, bool>>>(),
                It.IsAny<bool>(),
                null))
                .ReturnsAsync(user);

            _mapperMock.Setup(x => x.Map<SupportService>(request))
                .Returns(supportService);

            _dbContextMock.Setup(x => x.SupportServices.AddAsync(
                It.IsAny<SupportService>(),
                It.IsAny<CancellationToken>()))
                .ReturnsAsync((SupportService s, CancellationToken _) =>
                {
                    var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<SupportService>>();
                    mockEntry.Setup(e => e.Entity).Returns(s);
                    return mockEntry.Object;
                });

            _dbContextMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var expectedDto = new SupportServiceDTO();
            _mapperMock.Setup(x => x.Map<SupportServiceDTO>(supportService))
                .Returns(expectedDto);

            // Act
            var result = await _controller.SendEmail(request);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);

            var apiResponse = okResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.True);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(apiResponse.Result, Is.EqualTo(expectedDto));
        }

        [Test]
        public async Task SendEmail_WhenExceptionThrown_ReturnsInternalServerError()
        {
            // Arrange
            var request = new SupportServiceCreateDTO
            {
                Email = "test@test.com",
                Message = "Test message",
                FirstName = "Test",
                LastName = "User",
                PhoneNumber = "1234567890",
                UserId = "user1"
            };

            _userRepoMock.Setup(x => x.GetAsync(
                It.IsAny<Expression<Func<ApplicationUser, bool>>>(),
                It.IsAny<bool>(),
                null))
                .ThrowsAsync(new Exception("Test exception"));

            // Act
            var result = await _controller.SendEmail(request);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<ObjectResult>());
            var objectResult = result.Result as ObjectResult;
            Assert.That(objectResult, Is.Not.Null);
            Assert.That(objectResult.StatusCode, Is.EqualTo(StatusCodes.Status500InternalServerError));

            var apiResponse = objectResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
            Assert.That(apiResponse.ErrorMessages, Contains.Item("Test exception"));
        }

        [Test]
        public async Task SendEmail_WhenSuccessful_ShouldCallSendEmailFromSupportService()
        {
            // Arrange
            var request = new SupportServiceCreateDTO
            {
                Email = "test@test.com",
                FirstName = "Test",
                LastName = "User",
                Message = "Test message",
                PhoneNumber = "1234567890",
                UserId = "user1"
            };

            var user = new ApplicationUser
            {
                Id = "user1",
                Email = "test@test.com",
                FirstName = "Test"
            };

            _userRepoMock.Setup(x => x.GetAsync(
                It.IsAny<Expression<Func<ApplicationUser, bool>>>(),
                It.IsAny<bool>(),
                null))
                .ReturnsAsync(user);

            _mapperMock.Setup(x => x.Map<SupportService>(request))
                .Returns(new SupportService());

            // Act
            await _controller.SendEmail(request);

            // Assert
            _verificationRepoMock.Verify(x => x.SendEmailFromSupportService(
                "test@test.com",
                "Test",
                "Support Team",
                It.Is<string>(msg => msg.Contains("submitted successfully"))),
                Times.Once);
        }
    }
}













//using AutoMapper;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Query;
//using Microsoft.Extensions.Logging;
//using Moq;
//using NUnit.Framework;
//using StreamingWebAPI.Controllers;
//using StreamingWebAPI.Data;
//using StreamingWebAPI.Models;
//using StreamingWebAPI.Models.DTO.SupportServiceDTOS;
//using StreamingWebAPI.Repository.IRepository;
//using System;
//using System.Collections.Generic;
//using System.Linq.Expressions;
//using System.Net;
//using System.Threading;
//using System.Threading.Tasks;

//namespace StreamingWebAPI.Tests.Controllers
//{
//    [TestFixture]
//    public class SupportServiceControllerTests
//    {
//        private Mock<ILogger<SupportServiceController>> _loggerMock;
//        private Mock<IMapper> _mapperMock;
//        private Mock<IVerificationRepository> _verificationRepoMock;
//        private Mock<IApplicationUserRepository> _userRepoMock;
//        private Mock<ApplicationDbContext> _dbContextMock;
//        private SupportServiceController _controller;

//        [SetUp]
//        public void Setup()
//        {
//            _loggerMock = new Mock<ILogger<SupportServiceController>>();
//            _mapperMock = new Mock<IMapper>();
//            _verificationRepoMock = new Mock<IVerificationRepository>();
//            _userRepoMock = new Mock<IApplicationUserRepository>();
//            _dbContextMock = new Mock<ApplicationDbContext>();

//            // Mock DbSet for SupportServices
//            var supportServices = new List<SupportService>();
//            var mockSet = new Mock<DbSet<SupportService>>();
//            mockSet.As<IAsyncEnumerable<SupportService>>()
//                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
//                .Returns(new TestAsyncEnumerator<SupportService>(supportServices.GetEnumerator()));

//            mockSet.As<IQueryable<SupportService>>()
//                .Setup(m => m.Provider)
//                .Returns(new TestAsyncQueryProvider<SupportService>(supportServices.AsQueryable().Provider));

//            mockSet.As<IQueryable<SupportService>>()
//                .Setup(m => m.Expression)
//                .Returns(supportServices.AsQueryable().Expression);

//            _dbContextMock.Setup(x => x.SupportServices).Returns(mockSet.Object);

//            _controller = new SupportServiceController(
//                _loggerMock.Object,
//                _mapperMock.Object,
//                _verificationRepoMock.Object,
//                _userRepoMock.Object,
//                _dbContextMock.Object
//            );
//        }

//        [Test]
//        public async Task SendEmail_WithInvalidModel_ReturnsBadRequest()
//        {
//            // Arrange
//            _controller.ModelState.AddModelError("Error", "Model error");

//            // Act
//            var result = await _controller.SendEmail(null);

//            // Assert
//            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
//            var badRequestResult = result.Result as BadRequestObjectResult;
//            Assert.That(badRequestResult, Is.Not.Null);

//            var apiResponse = badRequestResult.Value as ApiResponse;
//            Assert.That(apiResponse, Is.Not.Null);
//            Assert.That(apiResponse.IsSuccess, Is.False);
//            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
//            Assert.That(apiResponse.ErrorMessages, Contains.Item("Object cannot be null"));
//        }

//        [Test]
//        public async Task SendEmail_WhenUserNotFound_ReturnsNotFound()
//        {
//            // Arrange
//            var request = new SupportServiceCreateDTO
//            {
//                Email = "nonexistent@test.com",
//                Message = "Test message",
//                FirstName = "Test",
//                LastName = "User",
//                PhoneNumber = "1234567890",
//                UserId = "user1"
//            };

//            _userRepoMock.Setup(x => x.GetAsync(
//                It.IsAny<Expression<Func<ApplicationUser, bool>>>(),
//                It.IsAny<bool>(),
//                null))
//                .ReturnsAsync((ApplicationUser)null);

//            // Act
//            var result = await _controller.SendEmail(request);

//            // Assert
//            Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
//            var notFoundResult = result.Result as NotFoundObjectResult;
//            var apiResponse = notFoundResult.Value as ApiResponse;

//            Assert.That(apiResponse.IsSuccess, Is.False);
//            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
//            Assert.That(apiResponse.ErrorMessages, Contains.Item("User not found with the email"));
//        }

//        [Test]
//        public async Task SendEmail_WithValidRequest_ReturnsSuccess()
//        {
//            // Arrange
//            var request = new SupportServiceCreateDTO
//            {
//                Email = "test@test.com",
//                FirstName = "Test",
//                LastName = "User",
//                Message = "Test message",
//                PhoneNumber = "1234567890",
//                UserId = "user1"
//            };

//            var user = new ApplicationUser
//            {
//                Id = "user1",
//                Email = "test@test.com",
//                FirstName = "Test"
//            };

//            var supportService = new SupportService
//            {
//                Id = Guid.NewGuid(),
//                Email = request.Email,
//                FirstName = request.FirstName,
//                LastName = request.LastName,
//                Message = request.Message,
//                PhoneNumber = request.PhoneNumber,
//                UserId = request.UserId,
//                User = user,
//                CreatedAt = DateTime.Now
//            };

//            _userRepoMock.Setup(x => x.GetAsync(
//                It.IsAny<Expression<Func<ApplicationUser, bool>>>(),
//                It.IsAny<bool>(),
//                null))
//                .ReturnsAsync(user);

//            _mapperMock.Setup(x => x.Map<SupportService>(request))
//                .Returns(supportService);

//            _dbContextMock.Setup(x => x.SupportServices.AddAsync(
//                It.IsAny<SupportService>(),
//                It.IsAny<CancellationToken>()))
//                .ReturnsAsync(() => {
//                    var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<SupportService>>();
//                    mockEntry.SetupGet(x => x.Entity).Returns(supportService);
//                    return mockEntry.Object;
//                });

//            _dbContextMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
//                .ReturnsAsync(1);

//            var expectedDto = new SupportServiceDTO();
//            _mapperMock.Setup(x => x.Map<SupportServiceDTO>(It.IsAny<SupportService>()))
//                .Returns(expectedDto);

//            // Act
//            var result = await _controller.SendEmail(request);

//            // Assert
//            Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
//            var okResult = result.Result as OkObjectResult;
//            var apiResponse = okResult.Value as ApiResponse;

//            Assert.That(apiResponse.IsSuccess, Is.True);
//            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
//            Assert.That(apiResponse.Result, Is.EqualTo(expectedDto));
//        }

//        [Test]
//        public async Task SendEmail_WhenExceptionThrown_ReturnsInternalServerError()
//        {
//            // Arrange
//            var request = new SupportServiceCreateDTO
//            {
//                Email = "test@test.com",
//                Message = "Test message",
//                FirstName = "Test",
//                LastName = "User",
//                PhoneNumber = "1234567890",
//                UserId = "user1"
//            };

//            _userRepoMock.Setup(x => x.GetAsync(
//                It.IsAny<Expression<Func<ApplicationUser, bool>>>(),
//                It.IsAny<bool>(),
//                null))
//                .ThrowsAsync(new Exception("Test exception"));

//            // Act
//            var result = await _controller.SendEmail(request);

//            // Assert
//            Assert.That(result.Result, Is.InstanceOf<ObjectResult>());
//            var objectResult = result.Result as ObjectResult;

//            Assert.That(objectResult.StatusCode, Is.EqualTo(StatusCodes.Status500InternalServerError));

//            var apiResponse = objectResult.Value as ApiResponse;
//            Assert.That(apiResponse.IsSuccess, Is.False);
//            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
//            Assert.That(apiResponse.ErrorMessages, Contains.Item("Test exception"));
//        }

//        [Test]
//        public async Task SendEmail_WhenSuccessful_ShouldCallSendEmailFromSupportService()
//        {
//            // Arrange
//            var request = new SupportServiceCreateDTO
//            {
//                Email = "test@test.com",
//                FirstName = "Test",
//                LastName = "User",
//                Message = "Test message",
//                PhoneNumber = "1234567890",
//                UserId = "user1"
//            };

//            var user = new ApplicationUser
//            {
//                Id = "user1",
//                Email = "test@test.com",
//                FirstName = "Test"
//            };

//            var supportService = new SupportService
//            {
//                Id = Guid.NewGuid(),
//                Email = request.Email,
//                FirstName = request.FirstName,
//                LastName = request.LastName,
//                Message = request.Message,
//                PhoneNumber = request.PhoneNumber,
//                UserId = request.UserId,
//                User = user,
//                CreatedAt = DateTime.Now
//            };

//            _userRepoMock.Setup(x => x.GetAsync(
//                It.IsAny<Expression<Func<ApplicationUser, bool>>>(),
//                It.IsAny<bool>(),
//                null))
//                .ReturnsAsync(user);

//            _mapperMock.Setup(x => x.Map<SupportService>(request))
//                .Returns(supportService);

//            _dbContextMock.Setup(x => x.SupportServices.AddAsync(
//                It.IsAny<SupportService>(),
//                It.IsAny<CancellationToken>()))
//                .ReturnsAsync(() => {
//                    var mockEntry = new Mock<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<SupportService>>();
//                    mockEntry.SetupGet(x => x.Entity).Returns(supportService);
//                    return mockEntry.Object;
//                });

//            _dbContextMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
//                .ReturnsAsync(1);

//            // Act
//            await _controller.SendEmail(request);

//            // Assert
//            _verificationRepoMock.Verify(x => x.SendEmailFromSupportService(
//                "test@test.com",
//                "Test",
//                "Support Team",
//                It.Is<string>(msg => msg.Contains("submitted successfully"))),
//                Times.Once);
//        }
//    }

//    // Helper classes for async testing
//    public class TestAsyncEnumerator<T> : IAsyncEnumerator<T>
//    {
//        private readonly IEnumerator<T> _inner;

//        public TestAsyncEnumerator(IEnumerator<T> inner)
//        {
//            _inner = inner;
//        }

//        public ValueTask DisposeAsync()
//        {
//            _inner.Dispose();
//            return new ValueTask();
//        }

//        public ValueTask<bool> MoveNextAsync()
//        {
//            return new ValueTask<bool>(_inner.MoveNext());
//        }

//        public T Current => _inner.Current;
//    }

//    public class TestAsyncQueryProvider<T> : IAsyncQueryProvider
//    {
//        private readonly IQueryProvider _inner;

//        public TestAsyncQueryProvider(IQueryProvider inner)
//        {
//            _inner = inner;
//        }

//        public IQueryable CreateQuery(Expression expression)
//        {
//            return new TestAsyncEnumerable<T>(expression);
//        }

//        public IQueryable<TElement> CreateQuery<TElement>(Expression expression)
//        {
//            return new TestAsyncEnumerable<TElement>(expression);
//        }

//        public object Execute(Expression expression)
//        {
//            return _inner.Execute(expression);
//        }

//        public TResult Execute<TResult>(Expression expression)
//        {
//            return _inner.Execute<TResult>(expression);
//        }

//        public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken = default)
//        {
//            var expectedResultType = typeof(TResult).GetGenericArguments()[0];
//            var executionResult = typeof(IQueryProvider)
//                .GetMethod(nameof(Execute), 1, new[] { typeof(Expression) })
//                .MakeGenericMethod(expectedResultType)
//                .Invoke(this, new[] { expression });

//            return (TResult)typeof(Task).GetMethod(nameof(Task.FromResult))
//                .MakeGenericMethod(expectedResultType)
//                .Invoke(null, new[] { executionResult });
//        }
//    }

//    public class TestAsyncEnumerable<T> : EnumerableQuery<T>, IAsyncEnumerable<T>, IQueryable<T>
//    {
//        public TestAsyncEnumerable(IEnumerable<T> enumerable) : base(enumerable) { }
//        public TestAsyncEnumerable(Expression expression) : base(expression) { }

//        public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default)
//        {
//            return new TestAsyncEnumerator<T>(this.AsEnumerable().GetEnumerator());
//        }
//    }
//}












//using AutoMapper;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;
//using Moq;
//using NUnit.Framework;
//using StreamingWebAPI.Controllers;
//using StreamingWebAPI.Data;
//using StreamingWebAPI.Models;
//using StreamingWebAPI.Models.DTO.SupportServiceDTOS;
//using StreamingWebAPI.Repository.IRepository;
//using System;
//using System.Linq.Expressions;
//using System.Net;
//using System.Threading.Tasks;

//namespace StreamingWebAPI.Tests.Controllers
//{
//    [TestFixture]
//    public class SupportServiceControllerTests
//    {
//        private Mock<ILogger<SupportServiceController>> _loggerMock;
//        private Mock<IMapper> _mapperMock;
//        private Mock<IVerificationRepository> _verificationRepoMock;
//        private Mock<IApplicationUserRepository> _userRepoMock;
//        private DbContextOptions<ApplicationDbContext> _dbContextOptions;
//        private ApplicationDbContext _dbContext;
//        private SupportServiceController _controller;

//        [SetUp]
//        public void Setup()
//        {
//            _loggerMock = new Mock<ILogger<SupportServiceController>>();
//            _mapperMock = new Mock<IMapper>();
//            _verificationRepoMock = new Mock<IVerificationRepository>();
//            _userRepoMock = new Mock<IApplicationUserRepository>();

//            // Use in-memory database for testing
//            _dbContextOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
//                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
//                .Options;

//            _dbContext = new ApplicationDbContext(_dbContextOptions);

//            _controller = new SupportServiceController(
//                _loggerMock.Object,
//                _mapperMock.Object,
//                _verificationRepoMock.Object,
//                _userRepoMock.Object,
//                _dbContext
//            );
//        }

//        [TearDown]
//        public void TearDown()
//        {
//            _dbContext.Dispose();
//        }

//        [Test]
//        public async Task SendEmail_WithInvalidModel_ReturnsBadRequest()
//        {
//            // Arrange
//            _controller.ModelState.AddModelError("Error", "Model error");

//            // Mock the controller's behavior to return a proper response
//            var expectedResponse = new ApiResponse
//            {
//                IsSuccess = false,
//                StatusCode = HttpStatusCode.BadRequest,
//                ErrorMessages = new List<string> { "Object cannot be null" }
//            };

//            // Act
//            var result = await _controller.SendEmail(null);

//            // Assert
//            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
//            var badRequestResult = result.Result as BadRequestObjectResult;

//            Assert.That(badRequestResult, Is.Not.Null);

//            var apiResponse = badRequestResult.Value as ApiResponse;
//            Assert.That(apiResponse, Is.Not.Null);

//            Assert.That(apiResponse.IsSuccess, Is.False);
//            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
//            Assert.That(apiResponse.ErrorMessages, Contains.Item("Object cannot be null"));
//        }
//        [Test]
//        public async Task SendEmail_WhenUserNotFound_ReturnsNotFound()
//        {
//            // Arrange
//            var request = new SupportServiceCreateDTO
//            {
//                Email = "nonexistent@test.com",
//                Message = "Test message",
//                FirstName = "Test",
//                LastName = "User",
//                PhoneNumber = "1234567890",
//                UserId = "user1"
//            };

//            _userRepoMock.Setup(x => x.GetAsync(
//                It.IsAny<Expression<Func<ApplicationUser, bool>>>(),
//                It.IsAny<bool>(), null))
//                .ReturnsAsync((ApplicationUser)null);

//            // Act
//            var result = await _controller.SendEmail(request);

//            // Assert
//            Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
//            var notFoundResult = result.Result as NotFoundObjectResult;
//            var apiResponse = notFoundResult.Value as ApiResponse;

//            Assert.That(apiResponse.IsSuccess, Is.False);
//            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
//            Assert.That(apiResponse.ErrorMessages, Contains.Item("User not found with the email"));
//        }

//        [Test]
//        public async Task SendEmail_WithValidRequest_ReturnsSuccess()
//        {
//            // Arrange
//            var request = new SupportServiceCreateDTO
//            {
//                Email = "test@test.com",
//                FirstName = "Test",
//                LastName = "User",
//                Message = "Test message",
//                PhoneNumber = "1234567890",
//                UserId = "user1"
//            };

//            var user = new ApplicationUser { Email = "test@test.com", FirstName = "Test" };

//            _userRepoMock.Setup(x => x.GetAsync(
//                It.IsAny<Expression<Func<ApplicationUser, bool>>>(),
//                It.IsAny<bool>(), null))
//                .ReturnsAsync(user);

//            var supportService = new SupportService();
//            _mapperMock.Setup(x => x.Map<SupportService>(request))
//                .Returns(supportService);

//            var expectedDto = new SupportServiceDTO();
//            _mapperMock.Setup(x => x.Map<SupportServiceDTO>(It.IsAny<SupportService>()))
//                .Returns(expectedDto);

//            // Act
//            var result = await _controller.SendEmail(request);

//            // Assert - Accept both OkObjectResult and ObjectResult with 200 status
//            Assert.That(result.Result, Is.InstanceOf<ObjectResult>());
//            var objectResult = result.Result as ObjectResult;
//            Assert.That(objectResult, Is.Not.Null);

//            // Check if status code is 200 (OK)
//            Assert.That(objectResult.StatusCode, Is.EqualTo(StatusCodes.Status200OK));

//            var apiResponse = objectResult.Value as ApiResponse;
//            Assert.That(apiResponse, Is.Not.Null);
//            Assert.That(apiResponse.IsSuccess, Is.True);
//            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
//            Assert.That(apiResponse.Result, Is.EqualTo(expectedDto));
//        }

//        [Test]
//        public async Task SendEmail_WhenExceptionThrown_ReturnsInternalServerError()
//        {
//            // Arrange
//            var request = new SupportServiceCreateDTO
//            {
//                Email = "test@test.com",
//                Message = "Test message",
//                FirstName = "Test",
//                LastName = "User",
//                PhoneNumber = "1234567890",
//                UserId = "user1"
//            };

//            _userRepoMock.Setup(x => x.GetAsync(
//                It.IsAny<Expression<Func<ApplicationUser, bool>>>(),
//                It.IsAny<bool>(), null))
//                .ThrowsAsync(new Exception("Test exception"));

//            // Act
//            var result = await _controller.SendEmail(request);

//            // Assert
//            Assert.That(result.Result, Is.InstanceOf<ObjectResult>());
//            var objectResult = result.Result as ObjectResult;

//            Assert.That(objectResult.StatusCode, Is.EqualTo(StatusCodes.Status500InternalServerError));

//            var apiResponse = objectResult.Value as ApiResponse;
//            Assert.That(apiResponse.IsSuccess, Is.False);
//            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
//            Assert.That(apiResponse.ErrorMessages, Contains.Item("Test exception"));
//        }

//        [Test]
//        public async Task SendEmail_WhenSuccessful_ShouldCallSendEmailFromSupportService()
//        {
//            // Arrange
//            var request = new SupportServiceCreateDTO
//            {
//                Email = "test@test.com",
//                FirstName = "Test",
//                LastName = "User",
//                Message = "Test message",
//                PhoneNumber = "1234567890",
//                UserId = "user1"
//            };

//            var user = new ApplicationUser { Email = "test@test.com", FirstName = "Test" };

//            _userRepoMock.Setup(x => x.GetAsync(
//                It.IsAny<Expression<Func<ApplicationUser, bool>>>(),
//                It.IsAny<bool>(), null))
//                .ReturnsAsync(user);

//            // Create a fully populated SupportService
//            var supportService = new SupportService
//            {
//                Email = request.Email,
//                FirstName = request.FirstName,
//                LastName = request.LastName,
//                Message = request.Message,
//                PhoneNumber = request.PhoneNumber,
//                UserId = request.UserId,
//                User = user,
//                CreatedAt = DateTime.Now
//            };

//            _mapperMock.Setup(x => x.Map<SupportService>(request))
//                .Returns(supportService);

//            // Mock the email sending
//            _verificationRepoMock.Setup(x => x.SendEmailFromSupportService(
//                It.IsAny<string>(),
//                It.IsAny<string>(),
//                It.IsAny<string>(),
//                It.IsAny<string>()))
//                .Returns(Task.CompletedTask);

//            // Act
//            await _controller.SendEmail(request);

//            // Assert
//            _verificationRepoMock.Verify(x => x.SendEmailFromSupportService(
//                "test@test.com",
//                "Test",
//                "Support Team",
//                It.Is<string>(msg => msg.Contains("submitted successfully"))),
//                Times.Once);
//        }
//    }
//}