using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using StreamingWebAPI.Controllers;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.WishlistDTOS;
using StreamingWebAPI.Repository.IRepository;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Net;
using System.Threading.Tasks;

namespace StreamingWebAPI.Tests.Controllers
{
    public class WishlistControllerTests
    {
        private Mock<IWishlistRepository> _mockWishlistRepo;
        private Mock<IContentRepository> _mockContentRepo;
        private Mock<IApplicationUserRepository> _mockUserRepo;
        private WishlistController _controller;

        [SetUp]
        public void Setup()
        {
            _mockWishlistRepo = new Mock<IWishlistRepository>();
            _mockContentRepo = new Mock<IContentRepository>();
            _mockUserRepo = new Mock<IApplicationUserRepository>();

            _controller = new WishlistController(
                _mockWishlistRepo.Object,
                _mockContentRepo.Object,
                _mockUserRepo.Object
            );
        }

        [Test]
        public async Task AddToWishlist_InvalidInput_ReturnsBadRequest()
        {
            var dto = new WishlistCreateDTO { UserId = "", ContentId = 0 };

            var result = await _controller.AddToWishlist(dto);

            Assert.That(result.Result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task AddToWishlist_ItemAlreadyExists_ReturnsBadRequest()
        {
            var dto = new WishlistCreateDTO { UserId = "user1", ContentId = 1 };

            _mockWishlistRepo.Setup(r => r.ExistsAsync(dto.UserId, dto.ContentId)).ReturnsAsync(true);

            var result = await _controller.AddToWishlist(dto);

            Assert.That(result.Result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task AddToWishlist_UserOrContentNotFound_ReturnsNotFound()
        {
            var dto = new WishlistCreateDTO { UserId = "user1", ContentId = 1 };

            _mockWishlistRepo.Setup(r => r.ExistsAsync(dto.UserId, dto.ContentId)).ReturnsAsync(false);
            _mockContentRepo.Setup(r => r.GetAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Content, bool>>>(), false, null)).ReturnsAsync((Content)null);
            _mockUserRepo.Setup(r => r.GetAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<ApplicationUser, bool>>>(), false, null)).ReturnsAsync((ApplicationUser)null);

            var result = await _controller.AddToWishlist(dto);

            Assert.That(result.Result, Is.TypeOf<NotFoundObjectResult>());
        }

        [Test]
        public async Task AddToWishlist_ValidInput_ReturnsOk()
        {
            var dto = new WishlistCreateDTO { UserId = "user1", ContentId = 1 };

            _mockWishlistRepo.Setup(r => r.ExistsAsync(dto.UserId, dto.ContentId)).ReturnsAsync(false);
            _mockContentRepo.Setup(r => r.GetAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Content, bool>>>(), false, null)).ReturnsAsync(new Content());
            _mockUserRepo.Setup(r => r.GetAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<ApplicationUser, bool>>>(), false, null)).ReturnsAsync(new ApplicationUser());
            _mockWishlistRepo.Setup(r => r.CreateAsync(It.IsAny<Wishlist>())).ReturnsAsync(new Wishlist());

            var result = await _controller.AddToWishlist(dto);

            Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        }

        [Test]
        public async Task RemoveFromWishlist_ItemNotFound_ReturnsNotFound()
        {
            _mockWishlistRepo.Setup(r => r.GetByUserAndContentAsync("user1", 1)).ReturnsAsync((Wishlist)null);

            var result = await _controller.RemoveFromWishlist("user1", 1);

            Assert.That(result.Result, Is.TypeOf<NotFoundObjectResult>());
        }

        [Test]
        public async Task RemoveFromWishlist_ItemFound_ReturnsOk()
        {
            _mockWishlistRepo.Setup(r => r.GetByUserAndContentAsync("user1", 1)).ReturnsAsync(new Wishlist());

            var result = await _controller.RemoveFromWishlist("user1", 1);

            Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        }

        [Test]
        public async Task GetUserWishlist_ReturnsWishlistItems()
        {
            var wishlist = new List<Wishlist> {
                new Wishlist { ContentId = 1, UserId = "user1", Content = new Content { Id = 1, Title = "Test" } }
            };

            _mockWishlistRepo.Setup(r => r.GetAllAsync(
                It.IsAny<System.Linq.Expressions.Expression<System.Func<Wishlist, bool>>>(),
                0,
                5,
                "Content")).ReturnsAsync(wishlist);

            var result = await _controller.GetUserWishlist("user1");

            Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult?.Value, Is.TypeOf<ApiResponse>());
            var response = okResult?.Value as ApiResponse;
            Assert.That(response?.Result, Is.EqualTo(wishlist));
        }

        [Test]
        public async Task GetUserWishlist_EmptyWishlist_ReturnsEmptyList()
        {
            var wishlist = new List<Wishlist>();

            _mockWishlistRepo.Setup(r => r.GetAllAsync(
                It.IsAny<Expression<Func<Wishlist, bool>>>(), 0, 5, "Content"))
                .ReturnsAsync(wishlist);

            var result = await _controller.GetUserWishlist("user1");

            Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
            var response = (result.Result as OkObjectResult)?.Value as ApiResponse;
            Assert.That(response?.Result, Is.Empty);
        }

        [Test]
        public async Task AddToWishlist_ContentNotFound_ReturnsNotFound()
        {
            var dto = new WishlistCreateDTO { UserId = "user1", ContentId = 1 };

            _mockWishlistRepo.Setup(r => r.ExistsAsync(dto.UserId, dto.ContentId)).ReturnsAsync(false);
            _mockContentRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null)).ReturnsAsync((Content)null);
            _mockUserRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null)).ReturnsAsync(new ApplicationUser());

            var result = await _controller.AddToWishlist(dto);

            Assert.That(result.Result, Is.TypeOf<NotFoundObjectResult>());
        }

        [Test]
        public async Task AddToWishlist_UserNotFound_ReturnsNotFound()
        {
            var dto = new WishlistCreateDTO { UserId = "user1", ContentId = 1 };

            _mockWishlistRepo.Setup(r => r.ExistsAsync(dto.UserId, dto.ContentId)).ReturnsAsync(false);
            _mockContentRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null)).ReturnsAsync(new Content());
            _mockUserRepo.Setup(r => r.GetAsync(It.IsAny<Expression<Func<ApplicationUser, bool>>>(), false, null)).ReturnsAsync((ApplicationUser)null);

            var result = await _controller.AddToWishlist(dto);

            Assert.That(result.Result, Is.TypeOf<NotFoundObjectResult>());
        }

        [Test]
        public async Task RemoveFromWishList_Valid_ReturnsNoContentStatus()
        {
            var wishlist = new Wishlist { Id = 1, ContentId = 1, UserId = "user1" };
            _mockWishlistRepo.Setup(r => r.GetByUserAndContentAsync("user1", 1)).ReturnsAsync(wishlist);

            var result = await _controller.RemoveFromWishlist("user1", 1);
            var response = (result.Result as OkObjectResult)?.Value as ApiResponse;

            Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
            Assert.That(response?.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
            Assert.That(response.IsSuccess, Is.True);
        }

    }
}
