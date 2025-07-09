//using AutoMapper;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.Logging;
//using Moq;
//using NUnit;
//using StreamingWebAPI.Controllers;
//using StreamingWebAPI.Data;
//using StreamingWebAPI.Models;
//using StreamingWebAPI.Models.DTO.ContentDTOS;
//using StreamingWebAPI.Repository.IRepository;
//using StreamingWebAPI.Services;
//using System.Linq.Expressions;
//using System.Net;
//using System.Threading.Tasks;

//namespace StreamingWebAPI.Tests.Controllers
//{
//    [TestFixture]
//    public class ContentControllerTests
//    {
//        private Mock<IContentRepository> _contentRepository;
//        private Mock<IVideoService> _videoService;
//        private Mock<ILogger> _logger;
//        private Mock<IMapper> _mapper;
//        private Mock<ApplicationDbContext> _dbContext;
//        private Mock<IFfmpegService> _ffmpegService;
//        private Mock<ISubscriptionRepository> _subscriptionRepository;

//        private ContentController _contentController;

//        private List<Content> _contentList;
//        private List<ContentDTO> _contentDTOsList;
//        private ContentCreateDTO _contentCreateDTO;
//        private ContentUpdateDTO _contentUpdateDTO;
//        [SetUp]
//        public void Setup()
//        {
//            _contentRepository = new Mock<IContentRepository>();
//            _videoService = new Mock<IVideoService>();
//            _logger = new Mock<ILogger>();
//            _mapper = new Mock<IMapper>();
//            _dbContext = new Mock<ApplicationDbContext>();
//            _ffmpegService = new Mock<IFfmpegService>();
//            _subscriptionRepository = new Mock<ISubscriptionRepository>();


//            _contentController = new ContentController(
//     _logger.Object,
//     _contentRepository.Object,
//     _mapper.Object,
//     _videoService.Object,
//     _dbContext.Object,
//     _ffmpegService.Object,
//     _subscriptionRepository.Object);

//            _contentList = new List<Content>()
//            {
//                new Content() { Id = 1, Title="video1", Description="video1 description", Genre="genre1", Language="langugae1", VideoUrl="videouUrl1", ThumbnailUrl="thumbnailUrl1", ContentType="contentType1", Duration= new TimeOnly(1, 20), ReleaseDate= new DateOnly(2020, 12, 10)},
//                new Content() { Id = 2, Title="video2", Description="video2 description", Genre="genre2", Language="langugae2", VideoUrl="videouUrl2", ThumbnailUrl="thumbnailUrl2", ContentType="contentType2", Duration= new TimeOnly(1, 40), ReleaseDate= new DateOnly(2022, 10, 25)}
//            };
//            _contentDTOsList = new List<ContentDTO>()
//            {
//                new ContentDTO() { Id = 1, Title="video1", Description="video1 description", Genre="genre1", Language="langugae1", VideoUrl="videouUrl1", ThumbnailUrl="thumbnailUrl1", ContentType="contentType1", Duration= new TimeOnly(1, 20), ReleaseDate= new DateOnly(2020, 12, 10)},
//                new ContentDTO() { Id = 2, Title="video2", Description="video2 description", Genre="genre2", Language="langugae2", VideoUrl="videouUrl2", ThumbnailUrl="thumbnailUrl2", ContentType="contentType2", Duration= new TimeOnly(1, 40), ReleaseDate= new DateOnly(2022, 10, 25)}
//            };
//            _contentCreateDTO = new ContentCreateDTO
//            {
//                Title = "video1",
//                Description = "video1 description",
//                Genre = "genre1",
//                Language = "langugae1",
//                ContentType = "contentType1",
//                Duration = new TimeOnly(1, 20),
//                ReleaseDate = new DateOnly(2020, 12, 10)
//            };
//            _contentUpdateDTO = new ContentUpdateDTO
//            {
//                Id = 1,   
//                Title = "video1",
//                Description = "video1 description",
//                Genre = "genre1",
//                Language = "langugae1",
//                ContentType = "contentType1",
//                Duration = new TimeOnly(1, 20),
//                ReleaseDate = new DateOnly(2020, 12, 10)
//            };
//        }
//        //get all
//        [Test]
//        public async Task contentController_CheckContentList_ReturnsOk()
//        {
//            _contentRepository.Setup(c => c.GetAllAsync(It.IsAny<Expression<Func<Content, bool>>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).ReturnsAsync(_contentList);
//            _mapper.Setup(m => m.Map<IEnumerable<ContentDTO>>(_contentList)).Returns(_contentDTOsList);
//            var result = await _contentController.GetContentsList();
//            var okResult = result.Result as OkObjectResult;
//            Assert.That(okResult, Is.Not.Null);
//            var apiResponse = okResult.Value as ApiResponse;
//            Assert.That(apiResponse, Is.Not.Null);
//            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
//            Assert.That(apiResponse.IsSuccess, Is.True);
//            Assert.That(apiResponse.Result, Is.TypeOf<List<ContentDTO>>());
//        }

//        //get by id
//        [Test]
//        public async Task contentController_GetContentById_ReturnsOk()
//        {
//            var id = 1;
//            _contentRepository.Setup(c => c.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(),It.IsAny<bool>(), It.IsAny<string>())).ReturnsAsync(_contentList[0]);
//            _mapper.Setup(m => m.Map<ContentDTO>(_contentList[0])).Returns(_contentDTOsList[0]);
//            var result = await _contentController.GetContentById(id);
//            var okResult = result.Result as OkObjectResult;
//            Assert.That(okResult, Is.Not.Null);
//            var apiResponse = okResult.Value as ApiResponse;
//            Assert.That(apiResponse, Is.Not.Null);
//            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
//            Assert.That(apiResponse.IsSuccess, Is.True);
//            Assert.That(apiResponse.Result, Is.TypeOf<ContentDTO>());
//        }

//        [Test]
//        public async Task contentController_GetContentByIdExistingContentIsNull_ReturnsNotFound()
//        {
//            var id = 5;
//            _contentRepository.Setup(c => c.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null)).ReturnsAsync((Content) null);
//            var result = await _contentController.GetContentById(id);
//            var notFoundResult = result.Result as NotFoundObjectResult;
//            Assert.That(notFoundResult, Is.Not.Null);
//            var apiResponse = notFoundResult.Value as ApiResponse;
//            Assert.That(apiResponse, Is.Not.Null);
//            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
//            Assert.That(apiResponse.IsSuccess, Is.False);
//        }

//        [Test]
//        public async Task contentController_GetContentByIdInputIdZero_ReturnsBadRequest()
//        {
//            var id = 0;
//            var result = await _contentController.GetContentById(id);
//            var badRequestObjectResult = result.Result as BadRequestObjectResult;
//            Assert.That(badRequestObjectResult, Is.Not.Null);
//            var apiResponse = badRequestObjectResult.Value as ApiResponse;
//            Assert.That(apiResponse, Is.Not.Null);
//            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
//            Assert.That(apiResponse.IsSuccess, Is.False);
//        }

//        //delete
//        [Test]
//        public async Task contactController_DeleteContent_ReturnsOk()
//        {
//            var id = 1;
//            _contentRepository.Setup(c => c.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), It.IsAny<bool>(), It.IsAny<string>())).ReturnsAsync(_contentList[0]);
//            _mapper.Setup(m => m.Map<ContentDTO>(_contentList[0])).Returns(_contentDTOsList[0]);
//            _contentRepository.Setup(c => c.DeleteAsync(_contentList[0]));
//            var result = await _contentController.DeleteContent(id);
//            var okResult = result.Result as OkObjectResult;
//            Assert.That(okResult, Is.Not.Null);
//            var apiResponse = okResult.Value as ApiResponse;
//            Assert.That(apiResponse, Is.Not.Null);
//            Assert.That(apiResponse.IsSuccess, Is.True);
//            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
//        }
//        [Test]
//        public async Task contentController_DeleteContentExistingContentIsNull_ReturnsNotFound()
//        {
//            var id = 5;
//            _contentRepository.Setup(c => c.GetAsync(It.IsAny<Expression<Func<Content, bool>>>(), false, null)).ReturnsAsync((Content)null);
//            var result = await _contentController.GetContentById(id);
//            var notFoundResult = result.Result as NotFoundObjectResult;
//            Assert.That(notFoundResult, Is.Not.Null);
//            var apiResponse = notFoundResult.Value as ApiResponse;
//            Assert.That(apiResponse, Is.Not.Null);
//            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
//            Assert.That(apiResponse.IsSuccess, Is.False);
//        }

//        [Test]
//        public async Task contentController_DeleteContentInputIdZero_ReturnsBadRequest()
//        {
//            var id = 0;
//            var result = await _contentController.GetContentById(id);
//            var badRequestObjectResult = result.Result as BadRequestObjectResult;
//            Assert.That(badRequestObjectResult, Is.Not.Null);
//            var apiResponse = badRequestObjectResult.Value as ApiResponse;
//            Assert.That(apiResponse, Is.Not.Null);
//            Assert.That(apiResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
//            Assert.That(apiResponse.IsSuccess, Is.False);
//        }

//    }
//}
