using System.Collections.Generic;
using System.Linq.Expressions;
using System.Net;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using StreamingWebAPI.Controllers;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.ApplicationUserDTOS;
using StreamingWebAPI.Models.DTO.AuthDTOS;
using StreamingWebAPI.Repository.IRepository;


namespace StreamingWebAPI.Tests.Controllers
{
    [TestFixture]
    public class ApplicationUserControllerTests
    {
        private Mock<IApplicationUserRepository> _mockRepo;
        private Mock<ILogger<ApplicationUserController>> _mockLogger;
        private Mock<IMapper> _mockMapper;
        private Mock<IPasswordHasher<ApplicationUser>> _mockPasswordHasher;
        private ApplicationUserController _controller;

        [SetUp]
        public void SetUp()
        {
            _mockRepo = new Mock<IApplicationUserRepository>();
            _mockLogger = new Mock<ILogger<ApplicationUserController>>();
            _mockMapper = new Mock<IMapper>();
            _mockPasswordHasher = new Mock<IPasswordHasher<ApplicationUser>>();

            _controller = new ApplicationUserController(
                _mockRepo.Object,
                _mockLogger.Object,
                _mockMapper.Object,
                _mockPasswordHasher.Object);
        }

        //[Test]
        //public async Task GetUsersList_ReturnsOk_WithUsers()
        //{
        //    // Arrange
        //    var users = new List<ApplicationUser> { new ApplicationUser { Id = "123" } };
        //    var userDTOs = new List<ApplicationUserDTO> { new ApplicationUserDTO { Id = "123" } };

        //    _mockRepo.Setup(r => r.GetAllAsync(null,
        //                It.IsAny<int>(),
        //                It.IsAny<int>(),
        //                null))
        //             .ReturnsAsync(users);

        //    _mockMapper.Setup(m => m.Map<IEnumerable<ApplicationUserDTO>>(users))
        //               .Returns(userDTOs);

        //    // Act
        //    var result = await _controller.GetUsersList(); // ActionResult<ApiResponse>

        //    // Assert
        //    Assert.That(result.Result, Is.InstanceOf<OkObjectResult>(), "Expected OkObjectResult as ActionResult.Result");

        //    var okResult = result.Result as OkObjectResult;
        //    Assert.That(okResult?.Value, Is.InstanceOf<ApiResponse>(), "Expected ApiResponse in OkObjectResult.Value");

        //    var response = okResult?.Value as ApiResponse;
        //    Assert.That(response?.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        //    Assert.That(response?.IsSuccess, Is.True);
        //    Assert.That(response?.Result, Is.InstanceOf<IEnumerable<ApplicationUserDTO>>());
        //}

        [Test]
        public async Task GetUsersList_ReturnsOk_WithUsers()
        {
            var users = new List<ApplicationUser> { new ApplicationUser { Id = "1" } };

            _mockRepo.Setup(r => r.GetAllAsync(null,
                        It.IsAny<int>(),
                        It.IsAny<int>(),
                        null))
                     .ReturnsAsync(users);
            _mockMapper.Setup(m => m.Map<IEnumerable<ApplicationUserDTO>>(users))
                       .Returns(new List<ApplicationUserDTO> { new ApplicationUserDTO { Id = "1" } });

            var result = await _controller.GetUsersList();


            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult.Value, Is.InstanceOf<ApiResponse>());
            var response = okResult.Value as ApiResponse;
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.IsSuccess, Is.True);
        }

        [Test]
        public async Task GetUsersList_ReturnsBadRequest_OnException()
        {
            _mockRepo.Setup(r => r.GetAllAsync(null,
                        It.IsAny<int>(),
                        It.IsAny<int>(),
                        null))
                     .ThrowsAsync(new Exception("Database Error"));

            var result = await _controller.GetUsersList();

            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
            var response = ((BadRequestObjectResult)result.Result).Value as ApiResponse;
            Assert.That(response.IsSuccess, Is.False);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
            Assert.That(response.ErrorMessages, Contains.Item("Database Error"));
        }

        [Test]
        public async Task GetUserById_ReturnsOk_WhenUserFound()
        {
            var user = new ApplicationUser { Id = "1" };
           
            _mockRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null))
                     .ReturnsAsync(user);
            _mockMapper.Setup(m => m.Map<ApplicationUserDTO>(user))
                       .Returns(new ApplicationUserDTO { Id = "1" });

            var result = await _controller.GetUserById("1");

            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            var response = okResult.Value as ApiResponse;
            Assert.That(response.IsSuccess, Is.True);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task GetUserById_ReturnsNotFound()
        {
            _mockRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null))
                     .ReturnsAsync((ApplicationUser)null);

            var result = await _controller.GetUserById("invalid");

            var notFoundResult = result.Result as NotFoundObjectResult;
            Assert.That(notFoundResult, Is.Not.Null);
            var response = notFoundResult.Value as ApiResponse;
            Assert.That(response.IsSuccess, Is.False);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test]
        public async Task GetUserById_ReturnsBadRequest_WhenIdIsNullOrEmpty()
        {
            var result = await _controller.GetUserById("");

            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result.Result as BadRequestObjectResult;
            Assert.That(badRequestResult, Is.Not.Null);
            var response = badRequestResult.Value as ApiResponse;
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.IsSuccess, Is.False);
        }

        [Test]
        public async Task GetUserById_ReturnsBadRequest_OnException()
        {
            _mockRepo.Setup(r => r.GetAsync(u => u.Id == "123",false, null))
                     .ThrowsAsync(new Exception("Unexpected error"));

            var result = await _controller.GetUserById("123");

            var badRequestResult = result.Result as BadRequestObjectResult;
            Assert.That(badRequestResult, Is.Not.Null);
            var response = badRequestResult.Value as ApiResponse;
            Assert.That(response.IsSuccess, Is.False);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
            Assert.That(response.ErrorMessages, Contains.Item("Unexpected error"));
        }

        [Test]
        public async Task UpdateUser_ReturnsBadRequest_WhenUpdateDtoIsNull()
        {
            var result = await _controller.UpdateUser("1", null);

            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
            var response = (result.Result as BadRequestObjectResult).Value as ApiResponse;
            Assert.That(response.IsSuccess, Is.False);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task UpdateUser_ReturnsOk_WhenUserIsSuccessfullyUpdated()
        {
            // Arrange
            var dto = new ApplicationUserUpdateDTO
            {
                Id = "1",
                FirstName = "UpdatedFirst",
                LastName = "UpdatedLast"
            };

            var userFromDb = new ApplicationUser
            {
                Id = "1",
                FirstName = "OldFirst",
                LastName = "OldLast"
            };

            var updatedUser = new ApplicationUser
            {
                Id = "1",
                FirstName = "UpdatedFirst",
                LastName = "UpdatedLast"
            };

            _mockRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), true, null))
                     .ReturnsAsync(userFromDb);

            _mockRepo.Setup(r => r.UpdateUser(It.IsAny<ApplicationUser>()))
                     .ReturnsAsync(updatedUser);

            _mockMapper.Setup(m => m.Map(dto, userFromDb)); // map into tracked entity
            _mockMapper.Setup(m => m.Map<ApplicationUserDTO>(updatedUser))
                       .Returns(new ApplicationUserDTO
                       {
                           Id = "1",
                           FirstName = "UpdatedFirst",
                           LastName = "UpdatedLast"
                       });

            // Act
            var result = await _controller.UpdateUser("1", dto);

            // Assert
            Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
            var response = (result.Result as OkObjectResult).Value as ApiResponse;
            Assert.That(response.IsSuccess, Is.True);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            var responseDto = response.Result as ApplicationUserDTO;
            Assert.That(responseDto.FirstName, Is.EqualTo("UpdatedFirst"));
            Assert.That(responseDto.LastName, Is.EqualTo("UpdatedLast"));
        }

        [Test]
        public async Task UpdateUser_ReturnsBadRequest_IfIdMismatch()
        {
            var dto = new ApplicationUserUpdateDTO { Id = "2" };

            var result = await _controller.UpdateUser("1", dto);

            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task UpdateUser_ReturnsNotFound()
        {
            var dto = new ApplicationUserUpdateDTO { Id = "1" };
            _mockRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), true, null))
                     .ReturnsAsync((ApplicationUser)null);

            var result = await _controller.UpdateUser("1", dto);

            Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
        }

        [Test]
        public async Task UpdateUser_ReturnsBadRequest_WhenExceptionThrown()
        {
            var dto = new ApplicationUserUpdateDTO { Id = "1", FirstName = "Name" };

            _mockRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), true, null))
                     .ThrowsAsync(new Exception("Something went wrong"));

            var result = await _controller.UpdateUser("1", dto);

            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
            var response = (result.Result as BadRequestObjectResult)?.Value as ApiResponse;
            Assert.That(response, Is.Not.Null);
            Assert.That(response.IsSuccess, Is.False);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
            Assert.That(response.ErrorMessages[0], Does.Contain("Something went wrong"));
        }


        [Test]
        public async Task UpdatePassword_ReturnsBadRequest_SamePassword()
        {
            var dto = new PasswordDTO { Id = "1", Password = "pass" };
            var user = new ApplicationUser { Id = "1", PasswordHash = "hashed" };

            _mockRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null))
                     .ReturnsAsync(user);
            _mockPasswordHasher.Setup(p => p.VerifyHashedPassword(user, user.PasswordHash, dto.Password))
                                .Returns(PasswordVerificationResult.Success);

            var result = await _controller.UpdatePassword(dto);

            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task UpdatePassword_ReturnsBadRequest_WhenIdIsNull()
        {
            var dto = new PasswordDTO { Id = null, Password = "newpass" };

            var result = await _controller.UpdatePassword(dto);

            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
            var response = (result.Result as BadRequestObjectResult)?.Value as ApiResponse;
            Assert.That(response, Is.Not.Null);
            Assert.That(response.IsSuccess, Is.False);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task UpdatePassword_ReturnsNotFound_WhenUserNotFound()
        {
            var dto = new PasswordDTO { Id = "123", Password = "newpass" };

            _mockRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null))
                     .ReturnsAsync((ApplicationUser)null);

            var result = await _controller.UpdatePassword(dto);

            Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
            var response = (result.Result as NotFoundObjectResult)?.Value as ApiResponse;
            Assert.That(response, Is.Not.Null);
            Assert.That(response.IsSuccess, Is.False);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test]
        public async Task UpdatePassword_ReturnsOk_WhenPasswordUpdatedSuccessfully()
        {
            var dto = new PasswordDTO { Id = "1", Password = "newpass" };
            var user = new ApplicationUser { Id = "1", PasswordHash = "oldhash" };
            var updatedUser = new ApplicationUser { Id = "1", FirstName = "Updated" };

            _mockRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null))
                     .ReturnsAsync(user);

            _mockPasswordHasher.Setup(p => p.VerifyHashedPassword(user, user.PasswordHash, dto.Password))
                               .Returns(PasswordVerificationResult.Failed);

            _mockRepo.Setup(r => r.UpdatePassword(user, dto.Password))
                     .ReturnsAsync(updatedUser);

            _mockMapper.Setup(m => m.Map<ApplicationUserDTO>(It.IsAny<ApplicationUser>()))
                       .Returns(new ApplicationUserDTO { Id = "1", FirstName = "Updated" });

            var result = await _controller.UpdatePassword(dto);

            Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
            var response = (result.Result as OkObjectResult)?.Value as ApiResponse;
            Assert.That(response, Is.Not.Null);
            Assert.That(response.IsSuccess, Is.True);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Result, Is.InstanceOf<ApplicationUserDTO>());
        }

        [Test]
        public async Task UpdatePassword_ReturnsBadRequest_WhenExceptionThrown()
        {
            var dto = new PasswordDTO { Id = "1", Password = "pass" };

            _mockRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null))
                     .ThrowsAsync(new Exception("DB error"));

            var result = await _controller.UpdatePassword(dto);

            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
            var response = (result.Result as BadRequestObjectResult)?.Value as ApiResponse;
            Assert.That(response, Is.Not.Null);
            Assert.That(response.IsSuccess, Is.False);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
            Assert.That(response.ErrorMessages[0], Does.Contain("DB error"));
        }


        [Test]
        public async Task DeleteUser_ReturnsOk()
        {
            var user = new ApplicationUser { Id = "1" };
            _mockRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null))
                     .ReturnsAsync(user);

            var result = await _controller.DeleteUser("1");

            Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task DeleteUser_ReturnsBadRequest_WhenIdIsNull()
        {
            var result = await _controller.DeleteUser(null);

            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
            var response = (result.Result as BadRequestObjectResult)?.Value as ApiResponse;
            Assert.That(response, Is.Not.Null);
            Assert.That(response.IsSuccess, Is.False);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.ErrorMessages[0], Does.Contain("id should not be empty"));
        }

        [Test]
        public async Task DeleteUser_ReturnsNotFound_WhenUserDoesNotExist()
        {
            _mockRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null))
                     .ReturnsAsync((ApplicationUser)null);

            var result = await _controller.DeleteUser("nonexistent-id");

            Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
            var response = (result.Result as NotFoundObjectResult)?.Value as ApiResponse;
            Assert.That(response, Is.Not.Null);
            Assert.That(response.IsSuccess, Is.False);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(response.ErrorMessages[0], Does.Contain("user with id"));
        }

        [Test]
        public async Task DeleteUser_ReturnsBadRequest_WhenExceptionThrownInGet()
        {
            _mockRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null))
                     .ThrowsAsync(new Exception("DB failure"));

            var result = await _controller.DeleteUser("1");

            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
            var response = (result.Result as BadRequestObjectResult)?.Value as ApiResponse;
            Assert.That(response, Is.Not.Null);
            Assert.That(response.IsSuccess, Is.False);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
            Assert.That(response.ErrorMessages[0], Does.Contain("DB failure"));
        }

        [Test]
        public async Task DeleteUser_ReturnsBadRequest_WhenExceptionThrownInDelete()
        {
            var user = new ApplicationUser { Id = "1" };
            _mockRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null))
                     .ReturnsAsync(user);
            _mockRepo.Setup(r => r.DeleteAsync(user)).ThrowsAsync(new Exception("Delete failure"));

            var result = await _controller.DeleteUser("1");

            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
            var response = (result.Result as BadRequestObjectResult)?.Value as ApiResponse;
            Assert.That(response, Is.Not.Null);
            Assert.That(response.IsSuccess, Is.False);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
            Assert.That(response.ErrorMessages[0], Does.Contain("Delete failure"));
        }

    }
}