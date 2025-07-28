using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using StreamingWebAPI.Constants;
using StreamingWebAPI.Controllers;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.AuthDTOS;
using StreamingWebAPI.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace StreamingWebAPI.Tests.Controllers
{
    [TestFixture]
    public class AuthControllerTests
    {
        private Mock<IAuthRepository> _mockAuthRepository;
        private Mock<ILogger<AuthController>> _mockLogger;
        private AuthController _authController;
        private Mock<IMapper> _mapper;

        [SetUp]
        public void Setup()
        {
            _mockAuthRepository = new Mock<IAuthRepository>();
            _mapper = new Mock<IMapper>();
            _mockLogger = new Mock<ILogger<AuthController>>();
            _authController = new AuthController(_mockAuthRepository.Object, _mockLogger.Object, _mapper.Object);
        }
        [TearDown]
        public void TearDown()
        {
            _authController?.Dispose();
            _mockAuthRepository = null;
            _mockLogger = null;
        }

        [Test]
        public async Task Register_ShouldReturnBadRequest_WhenUsernameIsNotUnique()
        {
            var registrationRequest = new RegistrationRequestDTO { UserName = "testuser", Email = "test@example.com" };
            _mockAuthRepository.Setup(x => x.IsUniqueUser(registrationRequest.UserName)).Returns(false);
            var result = await _authController.Register(registrationRequest);
            var badRequestResult = result as BadRequestObjectResult;
            Assert.That(badRequestResult, Is.Not.Null);
            Assert.That(badRequestResult.StatusCode, Is.EqualTo(400));
        }

        [Test]
        public async Task Register_ShouldReturnBadRequest_WhenEmailIsNotUnique()
        {
            var registrationRequest = new RegistrationRequestDTO { UserName = "newuser", Email = "test@example.com" };
            _mockAuthRepository.Setup(x => x.IsUniqueUser(registrationRequest.UserName)).Returns(true);
            _mockAuthRepository.Setup(x => x.IsUniqueUser(registrationRequest.Email)).Returns(false);
            var result = await _authController.Register(registrationRequest);
            var badRequestResult = result as BadRequestObjectResult;
            Assert.That(badRequestResult, Is.Not.Null);
            Assert.That(badRequestResult.StatusCode, Is.EqualTo(400));
        }

        [Test]
        public async Task Register_ShouldReturnOk_WhenRegistrationIsSuccessful()
        {
            var registrationRequest = new RegistrationRequestDTO { UserName = "newuser", Email = "new@example.com" };
            _mockAuthRepository.Setup(x => x.IsUniqueUser(registrationRequest.UserName)).Returns(true);
            _mockAuthRepository.Setup(x => x.IsUniqueUser(registrationRequest.Email)).Returns(true);
            var apiResponse = new ApiResponse { IsSuccess = true, StatusCode = HttpStatusCode.OK };
            _mockAuthRepository.Setup(x => x.Register(registrationRequest)).ReturnsAsync(apiResponse);
            var result = await _authController.Register(registrationRequest);
            var okResult = result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult.StatusCode, Is.EqualTo(200));
        }

        [Test]
        public async Task Register_ShouldReturnBadRequest_WhenRoleIsInvalid()
        {
            var registrationRequest = new RegistrationRequestDTO
            {
                UserName = "user",
                Email = "user@example.com",
                Role = (RolesDTO)999 // invalid role
            };

            _mockAuthRepository.Setup(x => x.IsUniqueUser(registrationRequest.UserName)).Returns(true);
            _mockAuthRepository.Setup(x => x.IsUniqueUser(registrationRequest.Email)).Returns(true);

            var result = await _authController.Register(registrationRequest);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task Register_ShouldReturnBadRequest_WhenRepositoryFails()
        {
            var registrationRequest = new RegistrationRequestDTO
            {
                UserName = "testuser",
                Email = "test@example.com",
                Password = "pass",
                Role = RolesDTO.User
            };

            _mockAuthRepository.Setup(x => x.IsUniqueUser(registrationRequest.UserName)).Returns(true);
            _mockAuthRepository.Setup(x => x.IsUniqueUser(registrationRequest.Email)).Returns(true);
            _mockAuthRepository.Setup(x => x.Register(registrationRequest)).ReturnsAsync(new ApiResponse
            {
                IsSuccess = false,
                StatusCode = HttpStatusCode.BadRequest
            });

            var result = await _authController.Register(registrationRequest);

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }


        [Test]
        public async Task Login_ShouldReturnBadRequest_WhenFieldsAreEmpty()
        {
            var loginRequest = new LoginRequestDTO { UserName = null, Password = null };
            var result = await _authController.Login(loginRequest);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task Login_ShouldReturnOk_WhenLoginSucceeds()
        {
            var loginRequest = new LoginRequestDTO { UserName = "user", Password = "pass" };
            var apiResponse = new ApiResponse { IsSuccess = true, StatusCode = HttpStatusCode.OK };
            _mockAuthRepository.Setup(x => x.Login(loginRequest)).ReturnsAsync(apiResponse);

            var result = await _authController.Login(loginRequest);
            Assert.That(result, Is.TypeOf<OkObjectResult>());
        }

        [Test]
        public async Task Login_ShouldReturnBadRequest_WhenLoginFails()
        {
            var loginRequest = new LoginRequestDTO { UserName = "user", Password = "wrong" };
            var apiResponse = new ApiResponse { IsSuccess = false, StatusCode = HttpStatusCode.BadRequest };
            _mockAuthRepository.Setup(x => x.Login(loginRequest)).ReturnsAsync(apiResponse);

            var result = await _authController.Login(loginRequest);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task FetchUserDetails_ShouldReturnBadRequest_WhenTokenMissingUserId()
        {
            var httpContext = new DefaultHttpContext();
            httpContext.Request.Headers.Authorization = "Bearer fake_token";
            _authController.ControllerContext = new ControllerContext { HttpContext = httpContext };

            var result = await _authController.GetUserDetailsByToken();
            Assert.That(result.Result, Is.TypeOf<BadRequestObjectResult>());
        }


        [Test]
        public async Task Refresh_ShouldReturnBadRequest_WhenModelStateInvalid()
        {
            var tokenDto = new TokenDTO { AccessToken = "", RefreshToken = "" };
            _authController.ModelState.AddModelError("AccessToken", "Required");

            var result = await _authController.GetNewTokenFromRefreshToken(tokenDto);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task Refresh_ShouldReturnBadRequest_WhenTokenIsInvalid()
        {
            var tokenDto = new TokenDTO { RefreshToken = "invalid_token" };
            _mockAuthRepository.Setup(x => x.RefreshAccessToken(tokenDto)).ReturnsAsync((TokenDTO)null);
            var result = await _authController.GetNewTokenFromRefreshToken(tokenDto);
            var badRequestResult = result as BadRequestObjectResult;
            Assert.That(badRequestResult, Is.Not.Null);
            Assert.That(badRequestResult.StatusCode, Is.EqualTo(400));
        }

        [Test]
        public async Task Refresh_ShouldReturnOk_WhenTokenIsValid()
        {
            var tokenDto = new TokenDTO { RefreshToken = "valid_token" };
            var newTokenDto = new TokenDTO { AccessToken = "new_valid_token" };
            _mockAuthRepository.Setup(x => x.RefreshAccessToken(tokenDto)).ReturnsAsync(newTokenDto);
            var result = await _authController.GetNewTokenFromRefreshToken(tokenDto);
            var okResult = result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult.StatusCode, Is.EqualTo(200));
        }

        [Test]
        public async Task Revoke_ShouldReturnOk_WhenTokenIsValid()
        {
            var tokenDto = new TokenDTO { RefreshToken = "valid_token" };
            _mockAuthRepository.Setup(x => x.RevokeRefreshToken(tokenDto)).Returns(Task.CompletedTask);
            var result = await _authController.RevokeRefreshToken(tokenDto);
            var okResult = result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult.StatusCode, Is.EqualTo(200));
        }
        [Test]
        public async Task Revoke_ShouldReturnBadRequest_WhenTokenIsInvalid()
        {
            var tokenDto = new TokenDTO { RefreshToken = "" };
            _authController.ModelState.AddModelError("RefreshToken", "Refresh token is required");
            var result = await _authController.RevokeRefreshToken(tokenDto);
            var badRequestResult = result as BadRequestObjectResult;
            Assert.That(badRequestResult, Is.Not.Null);
            Assert.That(badRequestResult.StatusCode, Is.EqualTo(400));
            var response = badRequestResult.Value as ApiResponse;
            Assert.That(response, Is.Not.Null);
            Assert.That(response.IsSuccess, Is.False);
            Assert.That(response.ErrorMessages, Does.Contain("Invalid Input"));
        }

    }
}
