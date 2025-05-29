using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using StreamingWebAPI.Controllers;
using StreamingWebAPI.Models.DTO.AuthDTOS;
using StreamingWebAPI.Models;
using StreamingWebAPI.Repository.IRepository;
using AutoMapper;
using Microsoft.AspNetCore.Identity;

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

        //[Test]
        //public async Task Login_ShouldReturnBadRequest_WhenCredentialsAreInvalid()
        //{
        //    var loginRequest = new LoginRequestDTO { UserName = "invaliduser", Password = "wrongpassword" };
        //    _mockAuthRepository.Setup(x => x.Login(loginRequest)).ReturnsAsync((TokenDTO)null);
        //    var result = await _authController.Login(loginRequest);
        //    var badRequestResult = result as BadRequestObjectResult;
        //    Assert.That(badRequestResult, Is.Not.Null);
        //    Assert.That(badRequestResult.StatusCode, Is.EqualTo(400));
        //}

        //[Test]
        //public async Task Login_ShouldReturnOk_WhenCredentialsAreValid()
        //{
        //    var loginRequest = new LoginRequestDTO { UserName = "validuser", Password = "correctpassword" };
        //    var tokenDto = new TokenDTO { AccessToken = "valid_token" };
        //    _mockAuthRepository.Setup(x => x.Login(loginRequest)).ReturnsAsync(tokenDto);
        //    var result = await _authController.Login(loginRequest);
        //    var okResult = result as OkObjectResult;
        //    Assert.That(okResult, Is.Not.Null);
        //    Assert.That(okResult.StatusCode, Is.EqualTo(200));
        //}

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
