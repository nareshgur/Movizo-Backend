using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Net;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using StreamingWebAPI.Constants;
using StreamingWebAPI.Controllers;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.SubscriptionDTOS;
using StreamingWebAPI.Repository;
using StreamingWebAPI.Repository.IRepository;

namespace StreamingWebAPI.Tests.Controllers
{
    [TestFixture]
    public class SubscriptionControllerTests
    {
        private Mock<ILogger> _loggerMock;
        private Mock<ISubscriptionRepository> _subscriptionRepositoryMock;
        private Mock<IMapper> _mapperMock;
        private SubscriptionController _controller;

        [SetUp]
        public void Setup()
        {
            _loggerMock = new Mock<ILogger>();
            _subscriptionRepositoryMock = new Mock<ISubscriptionRepository>();
            _mapperMock = new Mock<IMapper>();
            _controller = new SubscriptionController(_loggerMock.Object, _subscriptionRepositoryMock.Object, _mapperMock.Object);
        }

        [Test]
        public async Task GetAllSubscriptions_ReturnsAllSubscriptions()
        {
            // Arrange
            var subscriptions = new List<Subscription>
            {
                new Subscription { Id = 1, UserId = "user1", PlanId = 1 },
                new Subscription { Id = 2, UserId = "user2", PlanId = 2 }
            };

            var subscriptionDTOs = new List<SubscriptionDTO>
            {
                new SubscriptionDTO { Id = 1, UserId = "user1", PlanId = 1 },
                new SubscriptionDTO { Id = 2, UserId = "user2", PlanId = 2 }
            };

            _subscriptionRepositoryMock.Setup(repo => repo.GetAllAsync(It.IsAny<Expression<Func<Subscription, bool>>>(),
                        It.IsAny<int>(),
                        It.IsAny<int>(),
                        It.IsAny<string>()))
                .ReturnsAsync(subscriptions);

            _mapperMock.Setup(mapper => mapper.Map<IEnumerable<SubscriptionDTO>>(subscriptions))
                .Returns(subscriptionDTOs);

            // Act
            var result = await _controller.GetAllSubScriptions();

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);

            var apiResponse = okResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.True);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(apiResponse.Result, Is.EqualTo(subscriptionDTOs));
        }

        [Test]
        public async Task GetAllSubscriptions_WhenExceptionOccurs_ReturnsInternalServerError()
        {

            _subscriptionRepositoryMock.Setup(repo => repo.GetAllAsync(
                        It.IsAny<Expression<Func<Subscription, bool>>>(),
                        It.IsAny<int>(),
                        It.IsAny<int>(),
                        It.IsAny<string>()))
                     .ThrowsAsync(new Exception("Test exception"));
            // Act
            var result = await _controller.GetAllSubScriptions();

            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var objectResult = result as ObjectResult;
            Assert.That(objectResult.StatusCode, Is.EqualTo((int)HttpStatusCode.InternalServerError));

            var apiResponse = objectResult.Value as ApiResponse;
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.ErrorMessages, Does.Contain("Test exception"));

        }

        [Test]
        public async Task GetSubscriptionById_WithValidId_ReturnsSubscription()
        {
            // Arrange
            var subscription = new Subscription { Id = 1, UserId = "user1", PlanId = 1 };
            var subscriptionDTO = new SubscriptionDTO { Id = 1, UserId = "user1", PlanId = 1 };

            _subscriptionRepositoryMock.Setup(repo => repo.GetAsync(
                It.IsAny<Expression<Func<Subscription, bool>>>(),
                It.IsAny<bool>(),
                It.IsAny<string>()))
                .ReturnsAsync(subscription);

            _mapperMock.Setup(mapper => mapper.Map<SubscriptionDTO>(subscription))
                .Returns(subscriptionDTO);

            // Act
            var result = await _controller.GetSubscriptionById(1);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);

            var apiResponse = okResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.True);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(apiResponse.Result, Is.EqualTo(subscriptionDTO));
        }

        [Test]
        public async Task GetSubscriptionById_WithZeroId_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.GetSubscriptionById(0);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result.Result as BadRequestObjectResult;
            Assert.That(badRequestResult, Is.Not.Null);

            var apiResponse = badRequestResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(apiResponse.ErrorMessages, Does.Contain("id should not be emptry or zero"));
        }

        [Test]
        public async Task GetSubscriptionById_WithNonExistentId_ReturnsNotFound()
        {
            // Arrange
            _subscriptionRepositoryMock.Setup(repo => repo.GetAsync(
                It.IsAny<Expression<Func<Subscription, bool>>>(),
                It.IsAny<bool>(),
                It.IsAny<string>()))
                .ReturnsAsync((Subscription)null);

            // Act
            var result = await _controller.GetSubscriptionById(999);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
            var notFoundResult = result.Result as NotFoundObjectResult;
            Assert.That(notFoundResult, Is.Not.Null);

            var apiResponse = notFoundResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(apiResponse.ErrorMessages, Does.Contain("content with id: 999 id not found"));
        }

        [Test]
        public async Task GetByUserId_WithValidUserId_ReturnsSubscription()
        {
            // Arrange
            var subscription = new Subscription { Id = 1, UserId = "user1", PlanId = 1 };
            var subscriptionDTO = new SubscriptionDTO { Id = 1, UserId = "user1", PlanId = 1 };

            _subscriptionRepositoryMock.Setup(repo => repo.GetAsync(
                It.IsAny<Expression<Func<Subscription, bool>>>(),
                It.IsAny<bool>(),
                It.IsAny<string>()))
                .ReturnsAsync(subscription);

            _mapperMock.Setup(mapper => mapper.Map<SubscriptionDTO>(subscription))
                .Returns(subscriptionDTO);

            // Act
            var result = await _controller.GetByUserId("user1");

            // Assert
            Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);

            var apiResponse = okResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.True);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(apiResponse.Result, Is.EqualTo(subscriptionDTO));
        }

        [Test]
        public async Task GetByUserId_WithEmptyUserId_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.GetByUserId("");

            // Assert
            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result.Result as BadRequestObjectResult;
            Assert.That(badRequestResult, Is.Not.Null);

            var apiResponse = badRequestResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(apiResponse.ErrorMessages, Does.Contain("id should not be emptry or zero"));
        }

        [Test]
        public async Task GetByUserId_WithZeroUserId_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.GetByUserId("0");

            // Assert
            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result.Result as BadRequestObjectResult;
            Assert.That(badRequestResult, Is.Not.Null);

            var apiResponse = badRequestResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(apiResponse.ErrorMessages, Does.Contain("id should not be emptry or zero"));
        }

        [Test]
        public async Task GetByUserId_WithNonExistentUserId_ReturnsNotFound()
        {
            // Arrange
            string testUserId = "non-existent-user";
            _subscriptionRepositoryMock.Setup(repo => repo.GetAsync(
                It.IsAny<Expression<Func<Subscription, bool>>>(),
                It.IsAny<bool>(),
                It.IsAny<string>()))
                .ReturnsAsync((Subscription)null);

            // Act
            var result = await _controller.GetByUserId(testUserId);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
            var notFoundResult = result.Result as NotFoundObjectResult;
            Assert.That(notFoundResult, Is.Not.Null);

            var apiResponse = notFoundResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(apiResponse.ErrorMessages, Does.Contain($"content with id: {testUserId} id not found"));
        }

        [Test]
        public async Task GetByUserId_WhenExceptionOccurs_ReturnsInternalServerError()
        {
            // Arrange
            string testUserId = "valid-user";
            _subscriptionRepositoryMock.Setup(repo => repo.GetAsync(
                It.IsAny<Expression<Func<Subscription, bool>>>(),
                It.IsAny<bool>(),
                It.IsAny<string>()))
                .ThrowsAsync(new Exception("Test exception"));

            // Act
            var result = await _controller.GetByUserId(testUserId);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result.Result as BadRequestObjectResult;
            Assert.That(badRequestResult, Is.Not.Null);

            var apiResponse = badRequestResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
            Assert.That(apiResponse.ErrorMessages, Does.Contain("Test exception"));
        }

        [Test]
        public async Task CreateSubscription_WithValidData_ReturnsCreatedSubscription()
        {
            // Arrange
            var createDto = new SubscriptionCreateDTO
            {
                UserId = "user1",
                PlanId = 1,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(30),
                Status = Status.Active
            };

            var subscription = new Subscription
            {
                Id = 1,
                UserId = "user1",
                PlanId = 1,
                StartDate = createDto.StartDate,
                EndDate = createDto.EndDate,
                Status = Status.Active
            };

            var subscriptionDTO = new SubscriptionDTO
            {
                Id = 1,
                UserId = "user1",
                PlanId = 1,
                StartDate = createDto.StartDate,
                EndDate = createDto.EndDate,
                Status = Status.Active
            };

            _mapperMock.Setup(mapper => mapper.Map<Subscription>(createDto))
                .Returns(subscription);

            _subscriptionRepositoryMock.Setup(repo => repo.CreateAsync(subscription))
                .ReturnsAsync(subscription);

            _mapperMock.Setup(mapper => mapper.Map<SubscriptionDTO>(subscription))
                .Returns(subscriptionDTO);

            // Act
            var result = await _controller.CreateSubscription(createDto);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<CreatedAtActionResult>());
            var createdAtResult = result.Result as CreatedAtActionResult;
            Assert.That(createdAtResult, Is.Not.Null);

            var apiResponse = createdAtResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.True);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(apiResponse.Result, Is.EqualTo(subscriptionDTO));
        }

        [Test]
        public async Task CreateSubscription_WithNullData_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.CreateSubscription(null);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result.Result as BadRequestObjectResult;
            Assert.That(badRequestResult, Is.Not.Null);

            var apiResponse = badRequestResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);

            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(apiResponse.ErrorMessages, Does.Contain("Invalid plan data."));
        }

        [Test]
        public async Task DeleteByUserId_WithValidUserId_ReturnsOk()
        {
            // Arrange
            var subscription = new Subscription { Id = 1, UserId = "user1", PlanId = 1 };

            _subscriptionRepositoryMock.Setup(repo => repo.GetAsync(
                It.IsAny<Expression<Func<Subscription, bool>>>(),
                It.IsAny<bool>(),
                It.IsAny<string>()))
                .ReturnsAsync(subscription);

            // Act
            var result = await _controller.DeleteByUserId("user1");

            // Assert
            Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);

            var apiResponse = okResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.True);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task DeleteByUserId_WithEmptyUserId_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.DeleteByUserId("");

            // Assert
            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result.Result as BadRequestObjectResult;
            Assert.That(badRequestResult, Is.Not.Null);

            var apiResponse = badRequestResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(apiResponse.ErrorMessages, Does.Contain("id should not be emptry or zero"));
        }

        [Test]
        public async Task DeleteByUserId_WithNonExistentUserId_ReturnsNotFound()
        {
            // Arrange
            _subscriptionRepositoryMock.Setup(repo => repo.GetAsync(
                It.IsAny<Expression<Func<Subscription, bool>>>(),
                It.IsAny<bool>(),
                It.IsAny<string>()))
                .ReturnsAsync((Subscription)null);

            // Act
            var result = await _controller.DeleteByUserId("nonexistent");

            // Assert
            Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
            var notFoundResult = result.Result as NotFoundObjectResult;
            Assert.That(notFoundResult, Is.Not.Null);

            var apiResponse = notFoundResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(apiResponse.ErrorMessages, Does.Contain("content with id: nonexistent id not found"));
        }

        [Test]
        public async Task UpdateSubscriptionByUserId_WithMismatchedUserId_ReturnsBadRequest()
        {
            // Arrange
            var updateDto = new SubscriptionUpdateDTO
            {
                Id = 1,
                UserId = "user2",
                PlanId = 2
            };

            // Act
            var result = await _controller.UpdateSubscriptionByUserId("user1", updateDto);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result.Result as BadRequestObjectResult;
            Assert.That(badRequestResult, Is.Not.Null);

            var apiResponse = badRequestResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(apiResponse.ErrorMessages, Does.Contain("Cant able to fetch the record"));
        }

        [Test]
        public async Task UpdateSubscriptionByUserId_WithNullUpdateDTO_ReturnsBadRequest()
        {
            // Arrange
            string testUserId = "user1";

            // Act
            var result = await _controller.UpdateSubscriptionByUserId(testUserId, null);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result.Result as BadRequestObjectResult;
            Assert.That(badRequestResult, Is.Not.Null);

            var apiResponse = badRequestResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(apiResponse.ErrorMessages, Does.Contain("Cant able to fetch the record"));
        }

        [Test]
        public async Task UpdateSubscriptionByUserId_WithNonExistentSubscription_ReturnsNotFound()
        {
            // Arrange
            string testUserId = "user1";
            var updateDto = new SubscriptionUpdateDTO
            {
                UserId = testUserId,
                Id = 1,
                PlanId = 2
            };

            _subscriptionRepositoryMock.Setup(repo => repo.GetAsync(
                It.IsAny<Expression<Func<Subscription, bool>>>(),
                It.IsAny<bool>(),
                It.IsAny<string>()))
                .ReturnsAsync((Subscription)null);

            // Act
            var result = await _controller.UpdateSubscriptionByUserId(testUserId, updateDto);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
            var notFoundResult = result.Result as NotFoundObjectResult;
            Assert.That(notFoundResult, Is.Not.Null);

            var apiResponse = notFoundResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(apiResponse.ErrorMessages, Does.Contain($"Subscription with id {testUserId} not found."));
        }

        [Test]
        public async Task UpdateSubscriptionByUserId_WithValidData_ReturnsUpdatedSubscription()
        {
            // Arrange
            string testUserId = "user1";
            var updateDto = new SubscriptionUpdateDTO
            {
                UserId = testUserId,
                Id = 1,
                PlanId = 2,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(30),
                Status = Status.Active
            };

            var existingSubscription = new Subscription
            {
                Id = 1,
                UserId = testUserId,
                PlanId = 1
            };

            var updatedSubscription = new Subscription
            {
                Id = 1,
                UserId = testUserId,
                PlanId = 2,
                StartDate = updateDto.StartDate,
                EndDate = updateDto.EndDate,
                Status = Status.Active
            };

            var subscriptionDTO = new SubscriptionDTO
            {
                Id = 1,
                UserId = testUserId,
                PlanId = 2,
                StartDate = updateDto.StartDate,
                EndDate = updateDto.EndDate,
                Status = Status.Active
            };

            _subscriptionRepositoryMock.Setup(repo => repo.GetAsync(
                It.IsAny<Expression<Func<Subscription, bool>>>(),
                It.IsAny<bool>(),
                It.IsAny<string>()))
                .ReturnsAsync(existingSubscription);

            _subscriptionRepositoryMock.Setup(repo => repo.UpdateSubscription(It.IsAny<Subscription>()))
                .ReturnsAsync(updatedSubscription);

            _mapperMock.Setup(mapper => mapper.Map<SubscriptionDTO>(It.IsAny<Subscription>()))
                .Returns(subscriptionDTO);

            // Act
            var result = await _controller.UpdateSubscriptionByUserId(testUserId, updateDto);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);

            var apiResponse = okResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.True);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var resultDto = apiResponse.Result as SubscriptionDTO;
            Assert.That(resultDto, Is.Not.Null);
            Assert.That(resultDto.PlanId, Is.EqualTo(2));
            Assert.That(resultDto.UserId, Is.EqualTo(testUserId));
        }


        [Test]
        public async Task UpdateSubscriptionByUserId_WhenExceptionOccurs_ReturnsInternalServerError()
        {
            // Arrange
            string testUserId = "user1";
            var updateDto = new SubscriptionUpdateDTO
            {
                UserId = testUserId,
                Id = 1,
                PlanId = 2,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddMonths(1),
                Status = Constants.Status.Active
            };

            _subscriptionRepositoryMock.Setup(repo => repo.GetAsync(
                It.IsAny<Expression<Func<Subscription, bool>>>(),
                It.IsAny<bool>(),
                It.IsAny<string>()))
                .ThrowsAsync(new Exception("Test exception"));

            // Act
            var result = await _controller.UpdateSubscriptionByUserId(testUserId, updateDto);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result.Result as BadRequestObjectResult;
            Assert.That(badRequestResult, Is.Not.Null);

            var apiResponse = badRequestResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);

            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
            Assert.That(apiResponse.ErrorMessages, Does.Contain("Test exception"));
        }


        [Test]
        public async Task UpdateSubscriptionById_WithMismatchedId_ReturnsBadRequest()
        {
            // Arrange
            var updateDto = new SubscriptionUpdateDTO
            {
                Id = 2,
                UserId = "user1",
                PlanId = 2
            };

            // Act
            var result = await _controller.UpdateSubscriptionById(1, updateDto);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result.Result as BadRequestObjectResult;
            Assert.That(badRequestResult, Is.Not.Null);

            var apiResponse = badRequestResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(apiResponse.ErrorMessages, Does.Contain("Cant able to fetch the record"));
        }


        [Test]
        public async Task UpdateSubscriptionById_WithValidData_ReturnsUpdatedSubscription()
        {
            // Arrange
            // Reset controller to ensure clean state
            _controller = new SubscriptionController(
                _loggerMock.Object,
                _subscriptionRepositoryMock.Object,
                _mapperMock.Object);

            var updateDto = new SubscriptionUpdateDTO
            {
                Id = 1,
                UserId = "user1",
                PlanId = 2,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(30),
                Status = Status.Active
            };

            var existingSubscription = new Subscription
            {
                Id = 1,
                UserId = "user1",
                PlanId = 1,
                StartDate = DateTime.Now.AddDays(-30),
                EndDate = DateTime.Now,
                Status = Status.Expired
            };

            var updatedSubscription = new Subscription
            {
                Id = 1,
                UserId = "user1",
                PlanId = 2,
                StartDate = updateDto.StartDate,
                EndDate = updateDto.EndDate,
                Status = Status.Active
            };

            var subscriptionDTO = new SubscriptionDTO
            {
                Id = 1,
                UserId = "user1",
                PlanId = 2,
                StartDate = updateDto.StartDate,
                EndDate = updateDto.EndDate,
                Status = Status.Active
            };

            _subscriptionRepositoryMock.Setup(repo => repo.GetAsync(
                It.IsAny<Expression<Func<Subscription, bool>>>(),
                It.IsAny<bool>(),
                It.IsAny<string>()))
                .ReturnsAsync(existingSubscription);

            _subscriptionRepositoryMock.Setup(repo => repo.UpdateSubscription(It.IsAny<Subscription>()))
                .ReturnsAsync(updatedSubscription);

            _mapperMock.Setup(mapper => mapper.Map(updateDto, existingSubscription))
                .Returns(updatedSubscription);

            _mapperMock.Setup(mapper => mapper.Map<SubscriptionDTO>(It.IsAny<Subscription>()))
                .Returns(subscriptionDTO);

            // Act
            var result = await _controller.UpdateSubscriptionById(1, updateDto);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);

            var apiResponse = okResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.IsSuccess, Is.True);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            // Check Result is not null and is SubscriptionDTO
            Assert.That(apiResponse.Result, Is.Not.Null);
            Assert.That(apiResponse.Result, Is.InstanceOf<SubscriptionDTO>());

            // Compare individual properties
            var resultDto = apiResponse.Result as SubscriptionDTO;
            Assert.That(resultDto.Id, Is.EqualTo(subscriptionDTO.Id));
            Assert.That(resultDto.UserId, Is.EqualTo(subscriptionDTO.UserId));
            Assert.That(resultDto.PlanId, Is.EqualTo(subscriptionDTO.PlanId));
            Assert.That(resultDto.StartDate, Is.EqualTo(subscriptionDTO.StartDate));
            Assert.That(resultDto.EndDate, Is.EqualTo(subscriptionDTO.EndDate));
            Assert.That(resultDto.Status, Is.EqualTo(subscriptionDTO.Status));
        }

        [Test]
        public async Task UpdateSubscriptionById_WithNullUpdateDTO_ReturnsBadRequest()
        {
            // Arrange
            int id = 1;
            SubscriptionUpdateDTO updateDto = null;

            // Act
            var result = await _controller.UpdateSubscriptionById(id, updateDto);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequest = result.Result as BadRequestObjectResult;
            Assert.That(badRequest, Is.Not.Null);

            var response = badRequest.Value as ApiResponse;
            Assert.That(response, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.ErrorMessages, Does.Contain("Cant able to fetch the record"));
        }

        [Test]
        public async Task UpdateSubscriptionById_WithNonExistentId_ReturnsNotFound()
        {
            // Arrange
            int id = 99;
            var updateDto = new SubscriptionUpdateDTO
            {
                Id = 99,
                UserId = "userX",
                PlanId = 1,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddMonths(1),
                Status = Status.Active
            };

            _subscriptionRepositoryMock.Setup(repo => repo.GetAsync(
                It.IsAny<Expression<Func<Subscription, bool>>>(),
                It.IsAny<bool>(),
                It.IsAny<string>()))
                .ReturnsAsync((Subscription)null); // simulate not found

            // Act
            var result = await _controller.UpdateSubscriptionById(id, updateDto);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
            var notFound = result.Result as NotFoundObjectResult;
            Assert.That(notFound, Is.Not.Null);

            var response = notFound.Value as ApiResponse;
            Assert.That(response, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(response.ErrorMessages, Does.Contain($"Subscription with id {id} not found."));
        }

        [Test]
        public async Task UpdateSubscriptionById_WhenExceptionThrown_ReturnsInternalServerError()
        {
            // Arrange
            int id = 1;
            var updateDto = new SubscriptionUpdateDTO
            {
                Id = 1,
                UserId = "user1",
                PlanId = 2,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddDays(30),
                Status = Status.Active
            };

            _subscriptionRepositoryMock.Setup(repo => repo.GetAsync(
                It.IsAny<Expression<Func<Subscription, bool>>>(),
                It.IsAny<bool>(),
                It.IsAny<string>()))
                .ThrowsAsync(new Exception("Simulated exception"));

            // Act
            var result = await _controller.UpdateSubscriptionById(id, updateDto);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequest = result.Result as BadRequestObjectResult;
            Assert.That(badRequest, Is.Not.Null);

            var response = badRequest.Value as ApiResponse;
            Assert.That(response, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
            Assert.That(response.ErrorMessages, Does.Contain("Simulated exception"));
        }

    }
}