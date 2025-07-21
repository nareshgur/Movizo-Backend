//using System;
//using System.Collections.Generic;
//using System.Linq.Expressions;
//using System.Net;
//using System.Threading.Tasks;
//using AutoMapper;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;
//using Moq;
//using NUnit.Framework;
//using Org.BouncyCastle.Utilities;
//using StreamingWebAPI.Controllers;
//using StreamingWebAPI.Data;
//using StreamingWebAPI.Models;
//using StreamingWebAPI.Models.DTO.ContentDTOS;
//using StreamingWebAPI.Repository.IRepository;
//using StreamingWebAPI.Services;
//namespace StreamingWebAPI.Tests.Controllers
//{
//    [TestFixture]
//    public class ContentControllerTests
//    {
//        private Mock<ILogger> _loggerMock;
//        private Mock<IContentRepository> _contentRepoMock;
//        private Mock<IMapper> _mapperMock;
//        private Mock<IVideoService> _videoServiceMock;
//        private ApplicationDbContext _dbContext;
//        private ContentController _controller;
//        private Mock<ISubscriptionRepository> _subscriptionRepositoryMock;
//        private Mock<IFfmpegService> _fmpegServiceMock;



//        [SetUp]
//        public void Setup()
//        {
//            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
//                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
//                .Options;
//            _dbContext = new ApplicationDbContext(options);

//            _loggerMock = new Mock<ILogger>();
//            _contentRepoMock = new Mock<IContentRepository>();
//            _mapperMock = new Mock<IMapper>();
//            _videoServiceMock = new Mock<IVideoService>();

//            _controller = new ContentController(
//                _loggerMock.Object,
//                _contentRepoMock.Object,
//                _mapperMock.Object,
//                _videoServiceMock.Object,
//                _dbContext
//            );
//            var httpContext = new DefaultHttpContext();
//            httpContext.Request.Scheme = "http";
//            httpContext.Request.Host = new HostString("localhost");
//            _controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
//        }
//        private IFormFile GetMockFormFile(string fileName)
//        {
//            var bytes = new byte[] { 1, 2, 3 };
//            var stream = new MemoryStream(bytes);
//            stream.Position = 0;
//            return new FormFile(stream, 0, stream.Length, "Data", fileName)
//            {
//                Headers = new HeaderDictionary(),
//                ContentType = fileName.EndsWith(".mp4") ? "video/mp4" : "image/jpeg"
//                //ContentType = "application/octet-stream"
//            };
//        }

//        [TearDown]
//        public void TearDown()
//        {
//            _dbContext.Database.EnsureDeleted();
//            _dbContext.Dispose();
//        }


//        [Test]
//        public async Task GetContentsList_ReturnsOk_WhenDataFound()
//        {
//            var contents = new List<Content> { new Content { Id = 1, Title = "Test" } };

//            _contentRepoMock
//                .Setup(r => r.GetAllAsync(null, 1, 5, null))
//                .ReturnsAsync(contents);

//            _mapperMock
//                .Setup(m => m.Map<IEnumerable<ContentDTO>>(contents))
//                .Returns(new List<ContentDTO> { new ContentDTO { Id = 1, Title = "Test" } });

//            var result = await _controller.GetContentsList();

//            Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
//            var okResult = result.Result as OkObjectResult;
//            var response = okResult.Value as ApiResponse;
//            Assert.That(response.IsSuccess, Is.True);
//            Assert.That((response.Result as IEnumerable<ContentDTO>)?.Count(), Is.EqualTo(1));
//        }

//        [Test]
//        public async Task GetContentsList_ReturnsOk_WhenNoData()
//        {
//            var contents = new List<Content>();
//            var contentDTOs = new List<ContentDTO>();

//            _contentRepoMock.Setup(r => r.GetAllAsync(null, 1, 5, null))
//                .ReturnsAsync(contents);
//            _mapperMock.Setup(m => m.Map<IEnumerable<ContentDTO>>(contents))
//                .Returns(contentDTOs);

//            var result = await _controller.GetContentsList();

//            Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
//            var okResult = result.Result as OkObjectResult;
//            var response = okResult.Value as ApiResponse;
//            Assert.That(response.IsSuccess, Is.True);
//            Assert.That(response.Result, Is.Empty);
//        }

//        [Test]
//        public async Task GetContentsList_ReturnsBadRequest_OnException()
//        {
//            _contentRepoMock
//           .Setup(r => r.GetAllAsync(null, 1, 5, null))
//           .ThrowsAsync(new Exception("DB error"));


//            var result = await _controller.GetContentsList();

//            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
//            var response = (result.Result as BadRequestObjectResult)?.Value as ApiResponse;
//            Assert.That(response?.IsSuccess, Is.False);
//            Assert.That(response?.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
//            Assert.That(response?.ErrorMessages.Count, Is.GreaterThan(0));
//        }

//        [Test]
//        public async Task GetContentByGenre_ReturnsOk_WhenContentExists()
//        {
//            string genre = "Action";
//            var contents = new List<Content> { new Content { Id = 1, Genre = genre } };
//            var contentDTOs = new List<ContentDTO> { new ContentDTO { Id = 1, Genre = genre } };

//            _contentRepoMock.Setup(r => r.GetAllAsync(It.IsAny<Expression<Func<Content, bool>>>(), 1, 5, null))
//                .ReturnsAsync(contents);
//            _mapperMock.Setup(m => m.Map<IEnumerable<ContentDTO>>(contents))
//                .Returns(contentDTOs);

//            var result = await _controller.GetContentByGenre(genre);

//            Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
//            var ok = result.Result as OkObjectResult;
//            var response = ok.Value as ApiResponse;
//            Assert.That(response.IsSuccess, Is.True);
//            Assert.That(response.Result, Is.EqualTo(contentDTOs));
//        }

//        [Test]
//        public async Task GetContentByGenre_ReturnsNotFound_WhenNoContent()
//        {
//            string genre = "Fantasy";
//            _contentRepoMock.Setup(r => r.GetAllAsync(It.IsAny<Expression<Func<Content, bool>>>(), 1, 5, null))
//                .ReturnsAsync(new List<Content>());

//            var result = await _controller.GetContentByGenre(genre);

//            Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
//            var notFound = result.Result as NotFoundObjectResult;
//            var response = notFound.Value as ApiResponse;
//            Assert.That(response.IsSuccess, Is.False);
//            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
//        }

//        [Test]
//        public async Task GetContentByGenre_ReturnsBadRequest_WhenGenreIsNull()
//        {
//            var result = await _controller.GetContentByGenre(null);

//            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
//            var response = (result.Result as BadRequestObjectResult)?.Value as ApiResponse;
//            Assert.That(response.IsSuccess, Is.False);
//            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
//        }

//        [Test]
//        public async Task GetContentByGenre_ReturnsBadRequest_WhenGenreIsEmpty()
//        {
//            var result = await _controller.GetContentByGenre("");

//            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
//            var response = (result.Result as BadRequestObjectResult)?.Value as ApiResponse;
//            Assert.That(response.IsSuccess, Is.False);
//            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
//        }

//        [Test]
//        public async Task GetContentByGenre_ReturnsServerError_OnException()
//        {
//            _contentRepoMock.Setup(r => r.GetAllAsync(It.IsAny<Expression<Func<Content, bool>>>(), 1, 5, null))
//                .ThrowsAsync(new Exception("DB error"));

//            var result = await _controller.GetContentByGenre("Horror");

//            Assert.That(result.Result, Is.InstanceOf<ObjectResult>());
//            var response = (result.Result as ObjectResult)?.Value as ApiResponse;
//            Assert.That(response.IsSuccess, Is.False);
//            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
//            Assert.That(response.ErrorMessages, Contains.Item("DB error"));
//        }

//        [Test]
//        public async Task GetContentByGenre_ReturnsOk_WhenGenreIsCaseInsensitive()
//        {
//            var contents = new List<Content> { new Content { Id = 2, Genre = "Action" } };
//            var contentDTOs = new List<ContentDTO> { new ContentDTO { Id = 2, Genre = "Action" } };

//            _contentRepoMock.Setup(r => r.GetAllAsync(It.IsAny<Expression<Func<Content, bool>>>(), 1, 5, null))
//                .ReturnsAsync(contents);
//            _mapperMock.Setup(m => m.Map<IEnumerable<ContentDTO>>(contents))
//                .Returns(contentDTOs);

//            var result = await _controller.GetContentByGenre("action"); // lowercase input

//            Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
//        }

//        [Test]
//        public async Task GetContentById_ReturnsOk_WhenContentExists()
//        {
//            var content = new Content { Id = 1 };
//            var contentDto = new ContentDTO { Id = 1 };

//            _contentRepoMock
//                .Setup(r => r.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null))
//                .ReturnsAsync(content);

//            _mapperMock
//                .Setup(m => m.Map<ContentDTO>(content))
//                .Returns(contentDto);

//            var result = await _controller.GetContentById(1);

//            Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
//            var ok = result.Result as OkObjectResult;
//            var response = ok.Value as ApiResponse;
//            Assert.That(response.IsSuccess, Is.True);
//            Assert.That(response.Result, Is.EqualTo(contentDto));
//        }

//        [Test]
//        public async Task GetContentById_ReturnsBadRequest_WhenIdIsZero()
//        {
//            var result = await _controller.GetContentById(0);

//            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
//            var response = (result.Result as BadRequestObjectResult)?.Value as ApiResponse;
//            Assert.That(response?.IsSuccess, Is.False);
//            Assert.That(response?.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
//        }

//        [Test]
//        public async Task GetContentById_ReturnsNotFound_WhenNotExists()
//        {
//            _contentRepoMock.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null))
//                .ReturnsAsync((Content)null);

//            var result = await _controller.GetContentById(99);

//            Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
//            var response = (result.Result as NotFoundObjectResult)?.Value as ApiResponse;
//            Assert.That(response?.IsSuccess, Is.False);
//            Assert.That(response?.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
//        }

//        [Test]
//        public async Task GetContentById_ReturnsBadRequest_OnException()
//        {
//            _contentRepoMock
//                .Setup(r => r.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null))
//                .ThrowsAsync(new Exception("DB error"));

//            var result = await _controller.GetContentById(5);

//            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
//            var response = (result.Result as BadRequestObjectResult)?.Value as ApiResponse;
//            Assert.That(response.IsSuccess, Is.False);
//            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
//            Assert.That(response.ErrorMessages, Contains.Item("DB error"));
//        }

//        [Test]
//        public async Task GetContentIfSubscribed_ReturnsOk_WhenSubscribedAndContentExists()
//        {
//            var userId = Guid.NewGuid();
//            var contentId = 1;

//            _dbContext.Subscriptions.Add(new StreamingWebAPI.Models.Subscription
//            {
//                UserId = userId.ToString(),
//                Status = StreamingWebAPI.Constants.Status.Active,
//                EndDate = DateTime.UtcNow.AddDays(5)
//            });
//            await _dbContext.SaveChangesAsync();

//            var content = new Content { Id = contentId };
//            _contentRepoMock.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null))
//                .ReturnsAsync(content);
//            _mapperMock.Setup(m => m.Map<ContentDTO>(It.IsAny<Content>()))
//                .Returns(new ContentDTO { Id = contentId });

//            var result = await _controller.GetContentIfSubscribed(userId, contentId);

//            Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
//            var response = (result.Result as OkObjectResult)?.Value as ApiResponse;
//            Assert.That(response.IsSuccess, Is.True);
//            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
//        }

//        [Test]
//        public async Task GetContentIfSubscribed_ReturnsForbidden_WhenNoActiveSubscription()
//        {
//            var userId = Guid.NewGuid();
//            var contentId = 1;

//            // No subscription added

//            var result = await _controller.GetContentIfSubscribed(userId, contentId);

//            Assert.That(result.Result, Is.InstanceOf<ObjectResult>());
//            var response = (result.Result as ObjectResult)?.Value as ApiResponse;
//            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
//            Assert.That(response.IsSuccess, Is.False);
//        }

//        [Test]
//        public async Task GetContentIfSubscribed_ReturnsNotFound_WhenContentMissing()
//        {
//            var userId = Guid.NewGuid();
//            var contentId = 99;
//            _dbContext.Subscriptions.Add(new Subscription
//            {

//                UserId = userId.ToString(),
//                Status = Constants.Status.Active,
//                EndDate = DateTime.UtcNow.AddDays(5)
//            });
//            await _dbContext.SaveChangesAsync();

//            _contentRepoMock.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null))
//                .ReturnsAsync((Content)null);

//            var result = await _controller.GetContentIfSubscribed(userId, contentId);

//            Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
//            var response = (result.Result as NotFoundObjectResult)?.Value as ApiResponse;
//            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
//        }

//        [Test]
//        public async Task GetContentIfSubscribed_ReturnsBadRequest_OnException()
//        {
//            var userId = Guid.NewGuid();
//            var contentId = 1;

//            _dbContext.Subscriptions.Add(new StreamingWebAPI.Models.Subscription
//            {
//                UserId = userId.ToString(),
//                Status = StreamingWebAPI.Constants.Status.Active,
//                EndDate = DateTime.UtcNow.AddDays(5)
//            });
//            await _dbContext.SaveChangesAsync();

//            _contentRepoMock.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null))
//                .ThrowsAsync(new Exception("Simulated DB error"));

//            var result = await _controller.GetContentIfSubscribed(userId, contentId);

//            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
//            var response = (result.Result as BadRequestObjectResult)?.Value as ApiResponse;
//            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
//            Assert.That(response.ErrorMessages, Contains.Item("Simulated DB error"));
//        }

//        [Test]
//        public async Task GetVideoUrl_ReturnsOk_WhenContentExistsWithVideoUrl()
//        {
//            int id = 1;
//            var content = new Content { Id = id, VideoUrl = "http://localhost/Videos/test.mp4" };

//            _contentRepoMock.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null))
//                .ReturnsAsync(content);

//            var result = await _controller.GetVideoUrl(id);

//            Assert.That(result, Is.InstanceOf<OkObjectResult>());
//            var response = (result as OkObjectResult)?.Value as ApiResponse;
//            Assert.That(response?.IsSuccess, Is.True);
//            Assert.That(response?.StatusCode, Is.EqualTo(HttpStatusCode.OK));
//            Assert.That(response?.Result, Is.EqualTo($"/api/content/streamVideo/{id}"));
//        }

//        [Test]
//        public async Task GetVideoUrl_ReturnsBadRequest_WhenIdIsZero()
//        {
//            var result = await _controller.GetVideoUrl(0);

//            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
//            var response = (result as BadRequestObjectResult)?.Value as ApiResponse;
//            Assert.That(response?.IsSuccess, Is.False);
//            Assert.That(response?.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
//        }

//        [Test]
//        public async Task GetVideoUrl_ReturnsNotFound_WhenContentDoesNotExist()
//        {
//            _contentRepoMock.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null))
//                .ReturnsAsync((Content)null);

//            var result = await _controller.GetVideoUrl(99);

//            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
//            var response = (result as NotFoundObjectResult)?.Value as ApiResponse;
//            Assert.That(response?.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
//        }

//        [Test]
//        public async Task GetVideoUrl_ReturnsNotFound_WhenVideoUrlIsEmpty()
//        {
//            var content = new Content { Id = 1, VideoUrl = "" };

//            _contentRepoMock.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null))
//                .ReturnsAsync(content);

//            var result = await _controller.GetVideoUrl(1);

//            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
//            var response = (result as NotFoundObjectResult)?.Value as ApiResponse;
//            Assert.That(response?.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
//        }

//        [Test]
//        public async Task GetVideoUrl_ReturnsInternalServerError_OnException()
//        {
//            _contentRepoMock.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null))
//                .ThrowsAsync(new Exception("Database error"));

//            var result = await _controller.GetVideoUrl(1);

//            Assert.That(result, Is.InstanceOf<ObjectResult>());
//            var response = (result as ObjectResult)?.Value as ApiResponse;
//            Assert.That(response?.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
//            Assert.That(response?.ErrorMessages, Contains.Item("Database error"));
//        }

//        [Test]
//        public async Task StreamVideo_ReturnsPartialContent_WhenStreamExists()
//        {
//            // Arrange
//            var id = 1;
//            var content = new Content { Id = id, VideoUrl = "video.mp4" };

//            var stream = new MemoryStream();
//            _contentRepoMock.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null))
//                .ReturnsAsync(content);

//            _videoServiceMock.Setup(v => v.GetVideoStreamAsync(It.IsAny<string>(), It.IsAny<string>()))
//                .ReturnsAsync((stream, "video/mp4", 1000, 0, 999));

//            var httpContext = new DefaultHttpContext();
//            httpContext.Response.Body = new MemoryStream();

//            _controller.ControllerContext = new ControllerContext
//            {
//                HttpContext = httpContext
//            };

//            // Act
//            var result = await _controller.StreamVideo(id);

//            // Assert
//            Assert.That(result, Is.InstanceOf<EmptyResult>());
//            Assert.That(httpContext.Response.StatusCode, Is.EqualTo((int)HttpStatusCode.PartialContent));
//            Assert.That(httpContext.Response.Headers["Content-Range"].ToString(), Is.EqualTo("bytes 0-999/1000"));
//            Assert.That(httpContext.Response.ContentType, Is.EqualTo("video/mp4"));
//        }


//        [Test]
//        public async Task StreamVideo_ReturnsBadRequest_WhenIdIsZero()
//        {
//            var result = await _controller.StreamVideo(0);

//            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
//            var response = (result as BadRequestObjectResult)?.Value as ApiResponse;
//            Assert.That(response?.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
//        }

//        [Test]
//        public async Task StreamVideo_ReturnsNotFound_WhenContentNotFound()
//        {
//            _contentRepoMock.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null))
//                .ReturnsAsync((Content)null);

//            var result = await _controller.StreamVideo(10);

//            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
//            var response = (result as NotFoundObjectResult)?.Value as ApiResponse;
//            Assert.That(response?.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
//        }

//        [Test]
//        public async Task StreamVideo_ReturnsNotFound_WhenVideoUrlIsEmpty()
//        {
//            var content = new Content { Id = 2, VideoUrl = "" };

//            _contentRepoMock.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null))
//                .ReturnsAsync(content);

//            var result = await _controller.StreamVideo(2);

//            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
//            var response = (result as NotFoundObjectResult)?.Value as ApiResponse;
//            Assert.That(response?.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
//        }
//        [Test]
//        public async Task StreamVideo_ReturnsNotFound_WhenVideoStreamIsNull()
//        {
//            // Arrange
//            var id = 1;
//            var content = new Content { Id = id, VideoUrl = "video.mp4" };

//            _contentRepoMock.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null))
//                .ReturnsAsync(content);

//            _videoServiceMock.Setup(v => v.GetVideoStreamAsync(It.IsAny<string>(), It.IsAny<string>()))
//                .ReturnsAsync(((Stream)null, "video/mp4", 1000, 0, 999)); // stream is null

//            var httpContext = new DefaultHttpContext();
//            httpContext.Response.Body = new MemoryStream(); // ✅ set Response.Body

//            _controller.ControllerContext = new ControllerContext
//            {
//                HttpContext = httpContext
//            };

//            // Act
//            var result = await _controller.StreamVideo(id);

//            // Assert
//            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
//            var response = (result as NotFoundObjectResult)?.Value as ApiResponse;
//            Assert.That(response?.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
//            Assert.That(response?.IsSuccess, Is.False);
//            Assert.That(response?.ErrorMessages[0], Is.EqualTo("Video stream not available"));
//        }

//        [Test]
//        public async Task StreamVideo_ReturnsInternalServerError_OnException()
//        {
//            _contentRepoMock.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null))
//                .ThrowsAsync(new Exception("Something went wrong"));

//            var result = await _controller.StreamVideo(4);

//            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
//            var response = (result as BadRequestObjectResult)?.Value as ApiResponse;
//            Assert.That(response?.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
//            Assert.That(response?.ErrorMessages, Contains.Item("Something went wrong"));
//        }

//        //[Test]
//        //public async Task CreateContent_ReturnsOk_WhenContentCreatedSuccessfully()
//        //{
//        //    var contentCreateDTO = new ContentCreateDTO
//        //    {
//        //        Title = "Test",
//        //        Description = "Test Desc",
//        //        Genre = "Action",
//        //        ReleaseDate = DateOnly.FromDateTime(DateTime.Today),
//        //        Language = "English",
//        //        ContentType = "Movie",
//        //        VideoFile = GetMockFormFile("test.mp4"),
//        //        ThumbnailFile = GetMockFormFile("thumb.jpg")
//        //    };

//        //    var content = new Content { Id = 1, Title = "Test", VideoUrl = "http://localhost/Videos/test.mp4", ThumbnailUrl = "http://localhost/Thumbnails/thumb.jpg" };

//        //    _mapperMock.Setup(m => m.Map<Content>(It.IsAny<ContentCreateDTO>())).Returns(content);
//        //    _contentRepoMock.Setup(r => r.CreateAsync(It.IsAny<Content>())).ReturnsAsync(content);
//        //    _mapperMock.Setup(m => m.Map<ContentDTO>(It.IsAny<Content>())).Returns(new ContentDTO { Id = 1, Title = "Test" });

//        //    var result = await _controller.CreateContent(contentCreateDTO);

//        //    Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
//        //    var response = (result.Result as OkObjectResult)?.Value as ApiResponse;
//        //    Assert.That(response?.IsSuccess, Is.True);
//        //    Assert.That(response?.StatusCode, Is.EqualTo(HttpStatusCode.Created));
//        //}

//        //[Test]
//        //public async Task CreateContent_ReturnsBadRequest_WhenDTOIsNull()
//        //{
//        //    var result = await _controller.CreateContent(null);

//        //    Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
//        //    var response = (result.Result as BadRequestObjectResult)?.Value as ApiResponse;
//        //    Assert.That(response?.IsSuccess, Is.False);
//        //}

//        [Test]
//        public async Task CreateContent_ReturnsBadRequest_WhenModelStateInvalid()
//        {
//            _controller.ModelState.AddModelError("Title", "Required");

//            var dto = new ContentCreateDTO();
//            var result = await _controller.CreateContent(dto);

//            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
//        }

//        [Test]
//        public async Task CreateContent_ReturnsBadRequest_WhenVideoFileIsMissing()
//        {
//            var dto = new ContentCreateDTO { ThumbnailFile = GetMockFormFile("thumb.jpg") };

//            var result = await _controller.CreateContent(dto);

//            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
//        }

//        [Test]
//        public async Task CreateContent_ReturnsBadRequest_WhenThumbnailFileIsMissing()
//        {
//            var dto = new ContentCreateDTO { VideoFile = GetMockFormFile("video.mp4") };

//            var result = await _controller.CreateContent(dto);

//            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
//        }

//        [Test]
//        public async Task CreateContent_ReturnsInternalServerError_WhenRepositoryThrows()
//        {
//            var dto = new ContentCreateDTO
//            {
//                Title = "Test",
//                Description = "Test Desc",
//                Genre = "Action",
//                ReleaseDate = DateOnly.FromDateTime(DateTime.Today),
//                Language = "English",
//                ContentType = "Movie",
//                VideoFile = GetMockFormFile("test.mp4"),
//                ThumbnailFile = GetMockFormFile("thumb.jpg")
//            };

//            var content = new Content();

//            _mapperMock.Setup(m => m.Map<Content>(It.IsAny<ContentCreateDTO>())).Returns(content);
//            _contentRepoMock.Setup(r => r.CreateAsync(It.IsAny<Content>())).ThrowsAsync(new Exception("DB Failure"));

//            var result = await _controller.CreateContent(dto);

//            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
//            var response = (result.Result as BadRequestObjectResult)?.Value as ApiResponse;
//            Assert.That(response?.IsSuccess, Is.False);
//            Assert.That(response?.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
//        }










//        [Test]
//        public async Task DeleteContent_ReturnsBadRequest_WhenIdIsZero()
//        {
//            var result = await _controller.DeleteContent(0);

//            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
//        }

//        [Test]
//        public async Task DeleteContent_ReturnsNotFound_WhenNotFound()
//        {
//            _contentRepoMock.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null))
//                .ReturnsAsync((Content)null);

//            var result = await _controller.DeleteContent(999);

//            Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
//        }

//        [Test]
//        public async Task DeleteContent_ReturnsOk_WhenDeleted()
//        {
//            var content = new Content { Id = 1 };
//            _contentRepoMock.Setup(r => r.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null))
//                .ReturnsAsync(content);

//            var result = await _controller.DeleteContent(1);

//            Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
//        }

//    }
//}











































////using AutoMapper;
////using Microsoft.AspNetCore.Mvc;
////using Microsoft.Extensions.Logging;
////using Moq;
////using NUnit;
////using StreamingWebAPI.Controllers;
////using StreamingWebAPI.Models;
////using StreamingWebAPI.Models.DTO.ContentDTOS;
////using StreamingWebAPI.Repository.IRepository;
////using StreamingWebAPI.Services;
////using System.Linq.Expressions;
////using System.Net;
////using System.Threading.Tasks;

////namespace StreamingWebAPI.Tests.Controllers
////{
////    [TestFixture]
////    public class ContentControllerTests
////    {
////        private Mock<IContentRepository> _contentRepository;
////        private Mock<IVideoService> _videoService;
////        private Mock<ILogger> _logger;
////        private Mock<IMapper> _mapper;
////        private ContentController _contentController;

////        private List<Content> _contentList;
////        private List<ContentDTO> _contentDTOsList;
////        private ContentCreateDTO _contentCreateDTO;
////        private ContentUpdateDTO _contentUpdateDTO;
////        [SetUp]
////        public void Setup()
////        {
////            _contentRepository = new Mock<IContentRepository>();
////            _videoService = new Mock<IVideoService>();
////            _logger = new Mock<ILogger>();
////            _mapper = new Mock<IMapper>();

////            _contentController = new ContentController(_logger.Object, _contentRepository.Object, _mapper.Object, _videoService.Object);
////            _contentList = new List<Content>()
////            {
////                new Content() { Id = 1, Title="video1", Description="video1 description", Genre="genre1", Language="langugae1", VideoUrl="videouUrl1", ThumbnailUrl="thumbnailUrl1", ContentType="contentType1", Duration= new TimeOnly(1, 20), ReleaseDate= new DateOnly(2020, 12, 10)},
////                new Content() { Id = 2, Title="video2", Description="video2 description", Genre="genre2", Language="langugae2", VideoUrl="videouUrl2", ThumbnailUrl="thumbnailUrl2", ContentType="contentType2", Duration= new TimeOnly(1, 40), ReleaseDate= new DateOnly(2022, 10, 25)}
////            };
////            _contentDTOsList = new List<ContentDTO>()
////            {
////                new ContentDTO() { Id = 1, Title="video1", Description="video1 description", Genre="genre1", Language="langugae1", VideoUrl="videouUrl1", ThumbnailUrl="thumbnailUrl1", ContentType="contentType1", Duration= new TimeOnly(1, 20), ReleaseDate= new DateOnly(2020, 12, 10)},
////                new ContentDTO() { Id = 2, Title="video2", Description="video2 description", Genre="genre2", Language="langugae2", VideoUrl="videouUrl2", ThumbnailUrl="thumbnailUrl2", ContentType="contentType2", Duration= new TimeOnly(1, 40), ReleaseDate= new DateOnly(2022, 10, 25)}
////            };
////            _contentCreateDTO = new ContentCreateDTO
////            {
////                Title = "video1",
////                Description = "video1 description",
////                Genre = "genre1",
////                Language = "langugae1",
////                ContentType = "contentType1",
////                Duration = new TimeOnly(1, 20),
////                ReleaseDate = new DateOnly(2020, 12, 10)
////            };
////            _contentUpdateDTO = new ContentUpdateDTO
////            {
////                Id = 1,
////                Title = "video1",
////                Description = "video1 description",
////                Genre = "genre1",
////                Language = "langugae1",
////                ContentType = "contentType1",
////                Duration = new TimeOnly(1, 20),
////                ReleaseDate = new DateOnly(2020, 12, 10)
////            };
////        }
////        //get all
////        [Test]
////        public async Task contentController_CheckContentList_ReturnsOk()
////        {
////            _contentRepository.Setup(c => c.GetAllAsync(It.IsAny<Expression<Func<Content, bool>>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).ReturnsAsync(_contentList);
////            _mapper.Setup(m => m.Map<IEnumerable<ContentDTO>>(_contentList)).Returns(_contentDTOsList);
////            var result = await _contentController.GetContentsList();
////            var okResult = result.Result as OkObjectResult;
////            Assert.That(okResult, Is.Not.Null);
////            var apiResponse = okResult.Value as ApiResponse;
////            Assert.That(apiResponse, Is.Not.Null);
////            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
////            Assert.That(apiResponse.IsSuccess, Is.True);
////            Assert.That(apiResponse.Result, Is.TypeOf<List<ContentDTO>>());
////        }

////        //get by id
////        [Test]
////        public async Task contentController_GetContentById_ReturnsOk()
////        {
////            var id = 1;
////            _contentRepository.Setup(c => c.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), It.IsAny<bool>(), It.IsAny<string>())).ReturnsAsync(_contentList[0]);
////            _mapper.Setup(m => m.Map<ContentDTO>(_contentList[0])).Returns(_contentDTOsList[0]);
////            var result = await _contentController.GetContentById(id);
////            var okResult = result.Result as OkObjectResult;
////            Assert.That(okResult, Is.Not.Null);
////            var apiResponse = okResult.Value as ApiResponse;
////            Assert.That(apiResponse, Is.Not.Null);
////            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
////            Assert.That(apiResponse.IsSuccess, Is.True);
////            Assert.That(apiResponse.Result, Is.TypeOf<ContentDTO>());
////        }

////        [Test]
////        public async Task contentController_GetContentByIdExistingContentIsNull_ReturnsNotFound()
////        {
////            var id = 5;
////            _contentRepository.Setup(c => c.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null)).ReturnsAsync((Content)null);
////            var result = await _contentController.GetContentById(id);
////            var notFoundResult = result.Result as NotFoundObjectResult;
////            Assert.That(notFoundResult, Is.Not.Null);
////            var apiResponse = notFoundResult.Value as ApiResponse;
////            Assert.That(apiResponse, Is.Not.Null);
////            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
////            Assert.That(apiResponse.IsSuccess, Is.False);
////        }

////        [Test]
////        public async Task contentController_GetContentByIdInputIdZero_ReturnsBadRequest()
////        {
////            var id = 0;
////            var result = await _contentController.GetContentById(id);
////            var badRequestObjectResult = result.Result as BadRequestObjectResult;
////            Assert.That(badRequestObjectResult, Is.Not.Null);
////            var apiResponse = badRequestObjectResult.Value as ApiResponse;
////            Assert.That(apiResponse, Is.Not.Null);
////            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
////            Assert.That(apiResponse.IsSuccess, Is.False);
////        }

////        //delete
////        [Test]
////        public async Task contactController_DeleteContent_ReturnsOk()
////        {
////            var id = 1;
////            _contentRepository.Setup(c => c.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), It.IsAny<bool>(), It.IsAny<string>())).ReturnsAsync(_contentList[0]);
////            _mapper.Setup(m => m.Map<ContentDTO>(_contentList[0])).Returns(_contentDTOsList[0]);
////            _contentRepository.Setup(c => c.DeleteAsync(_contentList[0]));
////            var result = await _contentController.DeleteContent(id);
////            var okResult = result.Result as OkObjectResult;
////            Assert.That(okResult, Is.Not.Null);
////            var apiResponse = okResult.Value as ApiResponse;
////            Assert.That(apiResponse, Is.Not.Null);
////            Assert.That(apiResponse.IsSuccess, Is.True);
////            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
////        }
////        [Test]
////        public async Task contentController_DeleteContentExistingContentIsNull_ReturnsNotFound()
////        {
////            var id = 5;
////            _contentRepository.Setup(c => c.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null)).ReturnsAsync((Content)null);
////            var result = await _contentController.GetContentById(id);
////            var notFoundResult = result.Result as NotFoundObjectResult;
////            Assert.That(notFoundResult, Is.Not.Null);
////            var apiResponse = notFoundResult.Value as ApiResponse;
////            Assert.That(apiResponse, Is.Not.Null);
////            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
////            Assert.That(apiResponse.IsSuccess, Is.False);
////        }

////        [Test]
////        public async Task contentController_DeleteContentInputIdZero_ReturnsBadRequest()
////        {
////            var id = 0;
////            var result = await _contentController.GetContentById(id);
////            var badRequestObjectResult = result.Result as BadRequestObjectResult;
////            Assert.That(badRequestObjectResult, Is.Not.Null);
////            var apiResponse = badRequestObjectResult.Value as ApiResponse;
////            Assert.That(apiResponse, Is.Not.Null);
////            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
////            Assert.That(apiResponse.IsSuccess, Is.False);
////        }

////    }
////}
