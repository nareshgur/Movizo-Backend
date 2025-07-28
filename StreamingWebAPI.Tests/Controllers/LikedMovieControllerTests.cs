using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using StreamingWebAPI.Controllers;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.LikedMoviesDTOS;
using StreamingWebAPI.Repository.IRepository;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Net;
using System.Threading.Tasks;

namespace StreamingWebAPI.Tests.Controllers
{
    public class LikedMoviesControllerTests
    {
        private Mock<ILikedMovieRepository> _mockLikedMovieRepo;
        private Mock<IContentRepository> _mockContentRepo;
        private Mock<IApplicationUserRepository> _mockUserRepo;
        private LikedMovieController _controller;

        [SetUp]
        public void Setup()
        {
            _mockLikedMovieRepo = new Mock<ILikedMovieRepository>();
            _mockContentRepo = new Mock<IContentRepository>();
            _mockUserRepo = new Mock<IApplicationUserRepository>();

            _controller = new LikedMovieController(
                _mockLikedMovieRepo.Object,
                _mockContentRepo.Object,
                _mockUserRepo.Object
            );
        }

        [Test]
        public async Task AddToLikedMovie_InvalidInput_ReturnsBadRequest()
        {
            var dto = new LikedMovieCreateDTO { UserId = "", ContentId = 0 };

            var result = await _controller.AddToLikedMovies(dto);

            Assert.That(result.Result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task AddToLikedMovie_ItemAlreadyExists_ReturnsBadRequest()
        {
            var dto = new LikedMovieCreateDTO { UserId = "user1", ContentId = 1 };

            _mockLikedMovieRepo.Setup(r => r.ExistsAsync(dto.UserId, dto.ContentId)).ReturnsAsync(true);

            var result = await _controller.AddToLikedMovies(dto);

            Assert.That(result.Result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task AddToLikedMovie_UserOrContentNotFound_ReturnsNotFound()
        {
            var dto = new LikedMovieCreateDTO { UserId = "user1", ContentId = 1 };

            _mockLikedMovieRepo.Setup(r => r.ExistsAsync(dto.UserId, dto.ContentId)).ReturnsAsync(false);
            _mockContentRepo.Setup(r => r.GetAsync(It.IsAny<Expression<System.Func<Content, bool>>>(), false, null)).ReturnsAsync((Content)null);
            _mockUserRepo.Setup(r => r.GetAsync(It.IsAny<Expression<System.Func<ApplicationUser, bool>>>(), false, null)).ReturnsAsync((ApplicationUser)null);

            var result = await _controller.AddToLikedMovies(dto);

            Assert.That(result.Result, Is.TypeOf<NotFoundObjectResult>());
        }

        [Test]
        public async Task AAddToLikedMovie_ValidInput_ReturnsOk()
        {
            var dto = new LikedMovieCreateDTO { UserId = "user1", ContentId = 1 };

            _mockLikedMovieRepo.Setup(r => r.ExistsAsync(dto.UserId, dto.ContentId)).ReturnsAsync(false);
            _mockContentRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null)).ReturnsAsync(new Content());
            _mockUserRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null)).ReturnsAsync(new ApplicationUser());
            _mockLikedMovieRepo.Setup(r => r.CreateAsync(It.IsAny<LikedMovie>())).ReturnsAsync(new LikedMovie());

            var result = await _controller.AddToLikedMovies(dto);

            Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        }

        [Test]
        public async Task RemoveFromLikedMovie_ItemNotFound_ReturnsNotFound()
        {
            _mockLikedMovieRepo.Setup(r => r.GetByUserAndContentAsync("user1", 1)).ReturnsAsync((LikedMovie)null);

            var result = await _controller.RemoveFromLikedMovies("user1", 1);

            Assert.That(result.Result, Is.TypeOf<NotFoundObjectResult>());
        }

        [Test]
        public async Task RemoveFromLikedMovie_ItemFound_ReturnsOk()
        {
            _mockLikedMovieRepo.Setup(r => r.GetByUserAndContentAsync("user1", 1)).ReturnsAsync(new LikedMovie());

            var result = await _controller.RemoveFromLikedMovies("user1", 1);

            Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        }

        [Test]
        public async Task GetUserLikedMovie_ReturnsLikedMovieItems()
        {
            var likedMovie = new List<LikedMovie> {
                new LikedMovie { ContentId = 1, UserId = "user1", Content = new Content { Id = 1, Title = "Test" } }
            };

            _mockLikedMovieRepo.Setup(r => r.GetAllAsync(
                It.IsAny<Expression<Func<LikedMovie, bool>>>(),
                0,
                5,
                "Content")).ReturnsAsync(likedMovie);

            var result = await _controller.GetUserLikedMovies("user1");

            Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult?.Value, Is.TypeOf<ApiResponse>());
            var response = okResult?.Value as ApiResponse;
            Assert.That(response?.Result, Is.EqualTo(likedMovie));
        }

        [Test]
        public async Task GetUserLikedMovie_EmptyLikedMovie_ReturnsEmptyList()
        {
            var likedMovie = new List<LikedMovie>();

            _mockLikedMovieRepo.Setup(r => r.GetAllAsync(
                It.IsAny<Expression<Func<LikedMovie, bool>>>(), 0, 5, "Content"))
                .ReturnsAsync(likedMovie);

            var result = await _controller.GetUserLikedMovies("user1");

            Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
            var response = (result.Result as OkObjectResult)?.Value as ApiResponse;
            Assert.That(response?.Result, Is.Empty);
        }

        [Test]
        public async Task AddToLikedMovie_ContentNotFound_ReturnsNotFound()
        {
            var dto = new LikedMovieCreateDTO { UserId = "user1", ContentId = 1 };

            _mockLikedMovieRepo.Setup(r => r.ExistsAsync(dto.UserId, dto.ContentId)).ReturnsAsync(false);
            _mockContentRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null)).ReturnsAsync((Content)null);
            _mockUserRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null)).ReturnsAsync(new ApplicationUser());

            var result = await _controller.AddToLikedMovies(dto);

            Assert.That(result.Result, Is.TypeOf<NotFoundObjectResult>());
        }

        [Test]
        public async Task AddToLikedMovie_UserNotFound_ReturnsNotFound()
        {
            var dto = new LikedMovieCreateDTO { UserId = "user1", ContentId = 1 };

            _mockLikedMovieRepo.Setup(r => r.ExistsAsync(dto.UserId, dto.ContentId)).ReturnsAsync(false);
            _mockContentRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null)).ReturnsAsync(new Content());
            _mockUserRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null)).ReturnsAsync((ApplicationUser)null);

            var result = await _controller.AddToLikedMovies(dto);

            Assert.That(result.Result, Is.TypeOf<NotFoundObjectResult>());
        }

        [Test]
        public async Task RemoveFromLikedMovie_Valid_ReturnsNoContentStatus()
        {
            var likedMovie = new LikedMovie { Id = 1, ContentId = 1, UserId = "user1" };
            _mockLikedMovieRepo.Setup(r => r.GetByUserAndContentAsync("user1", 1)).ReturnsAsync(likedMovie);

            var result = await _controller.RemoveFromLikedMovies("user1", 1);
            var response = (result.Result as OkObjectResult)?.Value as ApiResponse;

            Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
            Assert.That(response?.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
            Assert.That(response.IsSuccess, Is.True);
        }

    }
}
