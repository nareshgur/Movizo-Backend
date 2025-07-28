using NUnit.Framework;
using Moq;
using Microsoft.AspNetCore.Mvc;
using StreamingWebAPI.Controllers;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.PlanDTOS;
using StreamingWebAPI.Repository.IRepository;
using Microsoft.Extensions.Logging;
using AutoMapper;
using System.Net;
using System.Collections.Generic;
using System.Threading.Tasks;
using StreamingWebAPI.Constants;
using System.Linq.Expressions;

namespace StreamingWebAPI.Tests.Controllers
{
    [TestFixture]
    public class PlanControllerTests
    {
        private Mock<ILogger<PlanController>> _mockLogger;
        private Mock<IPlanRepository> _mockPlanRepository;
        private Mock<IMapper> _mockMapper;
        private PlanController _controller;

        [SetUp]
        public void Setup()
        {
            _mockLogger = new Mock<ILogger<PlanController>>();
            _mockPlanRepository = new Mock<IPlanRepository>();
            _mockMapper = new Mock<IMapper>();

            _controller = new PlanController(
                _mockLogger.Object,
                _mockPlanRepository.Object,
                _mockMapper.Object
            );
        }


        [Test]
        public async Task GetPlansList_ReturnsOkResult_WithPlans()
        {
            // Arrange
            var plans = new List<Plan>
    {
        new Plan { Id = 1, Name = PlanType.Basic },
        new Plan { Id = 2, Name = PlanType.Standard }
    };

            var planDTOs = new List<PlanDTO>
    {
        new PlanDTO { Id = 1, Name = PlanType.Basic },
        new PlanDTO { Id = 2, Name = PlanType.Standard }
    };

            _mockPlanRepository.Setup(repo => repo.GetAllAsync(
                    null,
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    null
                ))
                .ReturnsAsync(plans);

            _mockMapper.Setup(m => m.Map<IEnumerable<PlanDTO>>(plans))
                .Returns(planDTOs);

            // Act
            var result = await _controller.GetPlansList();

            // Assert
            Assert.That(result, Is.InstanceOf<ActionResult<ApiResponse>>());

            var actionResult = (ActionResult<ApiResponse>)result;
            Assert.That(actionResult.Result, Is.InstanceOf<OkObjectResult>());

            var okResult = (OkObjectResult)actionResult.Result;
            Assert.That(okResult.Value, Is.InstanceOf<ApiResponse>());

            var apiResponse = (ApiResponse)okResult.Value;
            Assert.That(apiResponse.IsSuccess, Is.True);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(apiResponse.Result, Is.EqualTo(planDTOs));
        }

        [Test]
        public async Task GetPlansList_ReturnsBadRequest_WhenExceptionOccurs()
        {
            // Arrange
            _mockPlanRepository.Setup(repo => repo.GetAllAsync(
            null,
            It.IsAny<int>(),
            It.IsAny<int>(),
            null
        ))
                .ThrowsAsync(new System.Exception("Test exception"));


            var result = await _controller.GetPlansList();
            Assert.That(result, Is.InstanceOf<ActionResult<ApiResponse>>());
            var actionResult = (ActionResult<ApiResponse>)result;
            Assert.That(actionResult.Result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = (BadRequestObjectResult)actionResult.Result;
            Assert.That(badRequestResult.Value, Is.InstanceOf<ApiResponse>());
            var apiResponse = (ApiResponse)badRequestResult.Value;

            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
            Assert.That(apiResponse.ErrorMessages, Does.Contain("Test exception"));
        }


        [Test]
        public async Task GetPlanById_ReturnsPlan_WhenPlanExists()
        {

            var plan = new Plan { Id = 1, Name = PlanType.Basic };
            var planDTO = new PlanDTO { Id = 1, Name = PlanType.Basic };

            _mockPlanRepository.Setup(repo => repo.GetAsync(It.IsAny<Expression<Func<Plan, bool>>>(), false, null))
                .ReturnsAsync(plan);

            _mockMapper.Setup(m => m.Map<PlanDTO>(plan))
                .Returns(planDTO);


            var result = await _controller.GetPlanById(1);

            Assert.That(result, Is.InstanceOf<ActionResult<ApiResponse>>());

            var actionResult = result as ActionResult<ApiResponse>;
            Assert.That(actionResult, Is.Not.Null);
            Assert.That(actionResult.Result, Is.Null);

            var apiResponse = actionResult.Value;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(apiResponse.Result, Is.InstanceOf<PlanDTO>());
            Assert.That(apiResponse.Result, Is.EqualTo(planDTO));

        }

        [Test]
        public async Task GetPlanById_ReturnsNotFound_WhenPlanDoesNotExist()
        {
            // Arrange
            _mockPlanRepository.Setup(repo => repo.GetAsync(It.IsAny<Expression<Func<Plan, bool>>>(), false, null))
                .ReturnsAsync((Plan)null);

            // Act
            var result = await _controller.GetPlanById(1);

            Assert.That(result, Is.InstanceOf<ActionResult<ApiResponse>>());
            var actionResult = (ActionResult<ApiResponse>)result;
            Assert.That(actionResult.Result, Is.InstanceOf<NotFoundObjectResult>());
            Assert.That(actionResult.Value, Is.Null);
            var notFoundResult = (NotFoundObjectResult)actionResult.Result;
            var apiResponse = notFoundResult.Value as ApiResponse;


            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(apiResponse.ErrorMessages, Does.Contain("plan with id: 1 id not found"));

        }

        [Test]
        public async Task GetPlanById_ReturnsBadRequest_WhenExceptionOccurs()
        {
            // Arrange
            _mockPlanRepository.Setup(repo => repo.GetAsync(It.IsAny<Expression<Func<Plan, bool>>>(), false, null))
                .ThrowsAsync(new Exception("Unexpected error"));

            // Act
            var result = await _controller.GetPlanById(1);

            // Assert
            var actionResult = (ActionResult<ApiResponse>)result;
            Assert.That(actionResult.Result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequest = (BadRequestObjectResult)actionResult.Result;
            var apiResponse = (ApiResponse)badRequest.Value;

            Assert.That(apiResponse.IsSuccess, Is.False);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
            Assert.That(apiResponse.ErrorMessages, Does.Contain("Unexpected error"));
        }


        [Test]
        public async Task CreatePlan_ReturnsCreatedAtAction_WithValidInput()
        {
            // Arrange
            var createDto = new PlanCreateDTO
            {
                Name = PlanType.Basic,
                Price = 9.99,
                Duration = 30,
                Resolution = "HD"
            };

            var plan = new Plan
            {
                Id = 1,
                Name = PlanType.Basic,
                Price = 9.99,
                Duration = 30,
                Resolution = "HD"
            };

            var planDTO = new PlanDTO
            {
                Id = 1,
                Name = PlanType.Basic,
                Price = 9.99,
                Duration = 30,
                Resolution = "HD"
            };

            _mockMapper.Setup(m => m.Map<Plan>(createDto))
                .Returns(plan);

            _mockPlanRepository.Setup(repo => repo.CreateAsync(plan))
                .ReturnsAsync(plan);

            _mockMapper.Setup(m => m.Map<PlanDTO>(plan))
                .Returns(planDTO);

            // Act
            var result = await _controller.CreatePlan(createDto);

            // Assert
            Assert.That(result, Is.InstanceOf<ActionResult<ApiResponse>>());
            var actionResult = (ActionResult<ApiResponse>)result;
            Assert.That(actionResult.Result, Is.InstanceOf<CreatedAtActionResult>());
            // Assert.IsInstanceOf<CreatedAtActionResult>(result);
            var createdAtResult = (CreatedAtActionResult)actionResult.Result;
            Assert.That(createdAtResult, Is.Not.Null);
            Assert.That(createdAtResult.ActionName, Is.EqualTo(nameof(_controller.GetPlanById)));
            var apiResponse = createdAtResult.Value as ApiResponse;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(apiResponse.Result, Is.EqualTo(planDTO));


        }

        [Test]
        public async Task CreatePlan_ReturnsBadRequest_WhenInputIsNull()
        {
            // Act
            var result = await _controller.CreatePlan(null);

            Assert.That(result, Is.InstanceOf<ActionResult<ApiResponse>>());


            var actionResult = (ActionResult<ApiResponse>)result;
            Assert.That(actionResult.Result, Is.Null);
            Assert.That(actionResult.Value, Is.Not.Null);

            var apiResponse = actionResult.Value;
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(apiResponse.ErrorMessages, Does.Contain("Invalid plan data."));
        }


        [Test]
        public async Task CreatePlan_ReturnsBadRequest_WhenExceptionThrown()
        {
            // Arrange
            var createDto = new PlanCreateDTO
            {
                Name = PlanType.Basic,
                Price = 9.99,
                Duration = 30,
                Resolution = "HD"
            };

            _mockMapper.Setup(m => m.Map<Plan>(createDto)).Throws(new Exception("Mapping failed"));

            // Act
            var result = await _controller.CreatePlan(createDto);

            // Assert
            var actionResult = (ActionResult<ApiResponse>)result;
            var badRequest = (BadRequestObjectResult)actionResult.Result;
            var response = (ApiResponse)badRequest.Value;

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
            Assert.That(response.ErrorMessages, Does.Contain("Mapping failed"));
        }

        [Test]
        public async Task UpdatePlan_ReturnsOk_WithValidInput()
        {
            // Arrange
            var updateDto = new PlanUpdateDTO
            {
                Id = 1,
                Name = PlanType.Premium,
                Price = 14.99,
                Duration = 30,
                Resolution = "4K"
            };

            var existingPlan = new Plan
            {
                Id = 1,
                Name = PlanType.Basic,
                Price = 9.99,
                Duration = 30,
                Resolution = "HD"
            };

            var updatedPlan = new Plan
            {
                Id = 1,
                Name = PlanType.Premium,
                Price = 14.99,
                Duration = 30,
                Resolution = "4K"
            };

            var planDTO = new PlanDTO
            {
                Id = 1,
                Name = PlanType.Premium,
                Price = 14.99,
                Duration = 30,
                Resolution = "4K"
            };

            _mockPlanRepository.Setup(repo => repo.GetAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Plan, bool>>>(), true, null))
                .ReturnsAsync(existingPlan);

            _mockPlanRepository.Setup(repo => repo.UpdatePlan(It.IsAny<Plan>()))
                .ReturnsAsync(updatedPlan);

            _mockMapper.Setup(m => m.Map<PlanDTO>(updatedPlan))
                .Returns(planDTO);


            var result = await _controller.UpdatePlan(1, updateDto);

            Assert.That(result, Is.InstanceOf<ActionResult<ApiResponse>>());

            var actionResult = (ActionResult<ApiResponse>)result;
            Assert.That(actionResult.Result, Is.InstanceOf<OkObjectResult>());

            var okResult = (OkObjectResult)actionResult.Result;
            Assert.That(okResult.Value, Is.InstanceOf<ApiResponse>());

            var apiResponse = (ApiResponse)okResult.Value;
            Assert.That(apiResponse, Is.Not.Null);
            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(apiResponse.Result, Is.EqualTo(planDTO));

        }

        [Test]
        public async Task UpdatePlan_ReturnsBadRequest_WhenIdsDontMatch()
        {
            // Arrange
            var updateDto = new PlanUpdateDTO { Id = 2 };

            // Act
            var result = await _controller.UpdatePlan(1, updateDto);

            // Assert
            Assert.That(result, Is.InstanceOf<ActionResult<ApiResponse>>());
            var actionResult = (ActionResult<ApiResponse>)result;

            Assert.That(actionResult.Result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = (BadRequestObjectResult)actionResult.Result;

            Assert.That(badRequestResult.Value, Is.InstanceOf<ApiResponse>());
            var apiResponse = (ApiResponse)badRequestResult.Value;

            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(apiResponse.ErrorMessages, Does.Contain("Invalid plan update data."));
        }

        [Test]
        public async Task UpdatePlan_ReturnsNotFound_WhenPlanDoesNotExist()
        {
            // Arrange
            var updateDto = new PlanUpdateDTO { Id = 1 };
            _mockPlanRepository.Setup(repo => repo.GetAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Plan, bool>>>(), true, null))
                .ReturnsAsync((Plan)null);

            // Act
            var result = await _controller.UpdatePlan(1, updateDto);

            Assert.That(result, Is.InstanceOf<ActionResult<ApiResponse>>());
            var actionResult = (ActionResult<ApiResponse>)result;

            Assert.That(actionResult.Result, Is.InstanceOf<NotFoundObjectResult>());
            var notFoundResult = (NotFoundObjectResult)actionResult.Result;

            Assert.That(notFoundResult.Value, Is.InstanceOf<ApiResponse>());
            var apiResponse = (ApiResponse)notFoundResult.Value;

            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(apiResponse.ErrorMessages, Does.Contain("Plan with id 1 not found."));
        }

        [Test]
        public async Task UpdatePlan_ReturnsBadRequest_WhenExceptionThrown()
        {
            var updateDto = new PlanUpdateDTO
            {
                Id = 1,
                Name = PlanType.Premium,
                Price = 12.99,
                Duration = 30,
                Resolution = "HD"
            };

            var plan = new Plan { Id = 1 };

            _mockPlanRepository.Setup(repo => repo.GetAsync(It.IsAny<Expression<Func<Plan, bool>>>(), true, null))
                .ReturnsAsync(plan);

            _mockPlanRepository.Setup(repo => repo.UpdatePlan(It.IsAny<Plan>()))
                .ThrowsAsync(new Exception("DB update error"));

            // Act
            var result = await _controller.UpdatePlan(1, updateDto);

            // Assert
            var actionResult = (ActionResult<ApiResponse>)result;
            var badRequest = (BadRequestObjectResult)actionResult.Result;
            var response = (ApiResponse)badRequest.Value;

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
            Assert.That(response.ErrorMessages, Does.Contain("DB update error"));
        }

        [Test]
        public async Task DeletePlan_ReturnsOk_WhenPlanExists()
        {
            // Arrange
            var testId = 1;
            var plan = new Plan { Id = testId };

            // More forgiving mock setup
            _mockPlanRepository.Setup(repo => repo.GetAsync(
                It.IsAny<Expression<Func<Plan, bool>>>(), // Accept any expression
                It.IsAny<bool>(),                         // Accept any tracked value
                It.IsAny<string>()                        // Accept any includes
            )).ReturnsAsync(plan);

            _mockPlanRepository.Setup(repo => repo.DeleteAsync(plan))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _controller.DeletePlan(testId);

            // Debug output
            var resultType = result.Result?.GetType().Name ?? "null";
            Console.WriteLine($"Actual result type: {resultType}");

            // Assert
            Assert.That(result.Result, Is.InstanceOf<OkObjectResult>(),
                $"Expected OkObjectResult but got {resultType}");

            var okResult = (OkObjectResult)result.Result;
            var apiResponse = okResult.Value as ApiResponse;

            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.NoContent),
                $"Expected NoContent status but got {apiResponse.StatusCode}");
        }
        [Test]
        public async Task DeletePlan_ReturnsNotFound_WhenPlanDoesNotExist()
        {
            // Arrange
            _mockPlanRepository.Setup(repo => repo.GetAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Plan, bool>>>(), false, null))
                .ReturnsAsync((Plan)null);

            // Act
            var result = await _controller.DeletePlan(1);

            // Assert
            Assert.That(result, Is.InstanceOf<ActionResult<ApiResponse>>());
            var actionResult = (ActionResult<ApiResponse>)result;

            Assert.That(actionResult.Result, Is.InstanceOf<NotFoundObjectResult>());
            var notFoundResult = (NotFoundObjectResult)actionResult.Result;

            Assert.That(notFoundResult.Value, Is.InstanceOf<ApiResponse>());
            var apiResponse = (ApiResponse)notFoundResult.Value;

            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(apiResponse.ErrorMessages, Does.Contain("Plan with id 1 not found."));
        }

        [Test]
        public async Task DeletePlan_ReturnsBadRequest_WhenExceptionThrown()
        {
            var plan = new Plan { Id = 1 };

            _mockPlanRepository.Setup(repo => repo.GetAsync(It.IsAny<Expression<Func<Plan, bool>>>(), It.IsAny<bool>(), null))
                .ReturnsAsync(plan);

            _mockPlanRepository.Setup(repo => repo.DeleteAsync(plan))
                .ThrowsAsync(new Exception("Delete failed"));

            var result = await _controller.DeletePlan(1);

            var actionResult = (ActionResult<ApiResponse>)result;
            var badRequest = (BadRequestObjectResult)actionResult.Result;
            var response = (ApiResponse)badRequest.Value;

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
            Assert.That(response.ErrorMessages, Does.Contain("Delete failed"));
        }


    }

}
