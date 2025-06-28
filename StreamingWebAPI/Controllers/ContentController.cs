using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StreamingWebAPI.Constants;
using StreamingWebAPI.Data;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.ContentDTOS;
using StreamingWebAPI.Repository.IRepository;
using StreamingWebAPI.Services;
using System.Net;
using System.Text.RegularExpressions;

namespace StreamingWebAPI.Controllers
{
    [Route("api/Content")]
    [ApiController]
    public class ContentController : ControllerBase
    {
        private readonly IContentRepository _contentRepository;
        private readonly ApiResponse _apiResponse;
        private readonly ILogger _logger;
        private readonly IMapper _mapper;
        private readonly IVideoService _videoService;
        private readonly ApplicationDbContext _dbContext;
        public ContentController(ILogger logger, IContentRepository contentRepository, IMapper mapper, IVideoService videoService,ApplicationDbContext dbContext)
        {
            _apiResponse = new();
            _logger = logger;
            _contentRepository = contentRepository;
            _mapper = mapper;
            _videoService = videoService;
            _dbContext = dbContext;
        }

        [HttpGet("all")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse>> GetContentsList(int pageNumber = 1, int pageSize = 5)
        {
            try
            {
                _logger.LogInformation("Getting Content List");
                IEnumerable<Content> contents = await _contentRepository.GetAllAsync(pageNumber: pageNumber, pageSize: pageSize);
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.Result = _mapper.Map<IEnumerable<ContentDTO>>(contents);
                _logger.LogInformation("Content List Retrieved successfully");
                return Ok(_apiResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                _apiResponse.IsSuccess = false;
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.ErrorMessages.Add(ex.Message);
                _apiResponse.IsSuccess = false;
                return BadRequest(_apiResponse);
            }
        }

        [HttpGet("genre/{genre}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> GetContentByGenre(string genre, int pageNumber = 1, int pageSize = 5)
        {
            try
            {
                _logger.LogInformation($"Fetching movies by genre: {genre}");

                if (string.IsNullOrWhiteSpace(genre))
                {
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.ErrorMessages.Add("Genre cannot be null or empty.");
                    _apiResponse.IsSuccess = false;
                    return BadRequest(_apiResponse);
                }

                var contents = await _contentRepository.GetAllAsync(
                    filter: c => c.Genre.ToLower() == genre.ToLower(),pageNumber: pageNumber, pageSize: pageSize
                );

                if (!contents.Any())
                {
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add($"No content found for genre: {genre}");
                    _apiResponse.IsSuccess = false;
                    return NotFound(_apiResponse);
                }

                _apiResponse.Result = _mapper.Map<IEnumerable<ContentDTO>>(contents);
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.IsSuccess = true;

                return Ok(_apiResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while fetching content by genre: {ex.Message}");
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.ErrorMessages.Add(ex.Message);
                _apiResponse.IsSuccess = false;
                return StatusCode(500, _apiResponse);
            }
        }


        [HttpGet("contentById/{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> GetContentById(int id)
        {
            try
            {
                _logger.LogInformation($"Getting Content details with id:{id}");
                if(id == 0)
                {
                    string message = "id should not be empty or zero";
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.ErrorMessages.Add(message);
                    _apiResponse.IsSuccess = false;
                    _logger.LogError(message);
                    return BadRequest(_apiResponse);
                }
                Content content = await _contentRepository.GetAsync(c => c.Id == id, tracked: false);
                if (content == null)
                {
                    string message = $"content with id: {id} id not found";
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add(message);
                    _apiResponse.IsSuccess = false;
                    _logger.LogError(message);
                    return NotFound(_apiResponse);
                }
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.Result = _mapper.Map<ContentDTO>(content);
                _logger.LogInformation($"Data Retrieved succesfully for Content with id:{id}");
                return Ok(_apiResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.ErrorMessages.Add(ex.Message);
                _apiResponse.IsSuccess = false;
                return BadRequest(_apiResponse);
            }
        }


        [HttpGet("contentAccess")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> GetContentIfSubscribed(Guid userId, int contentId)
        {
            try
            {
                _logger.LogInformation($"Checking subscription for userId: {userId}, contentId: {contentId}");

                var userHasActiveSub = await _dbContext.Subscriptions
                    .AnyAsync(s => s.UserId.ToString() == userId.ToString() && s.Status == Status.Active && s.EndDate > DateTime.UtcNow);

                if (!userHasActiveSub)
                {
                    _apiResponse.StatusCode = HttpStatusCode.Forbidden;
                    _apiResponse.IsSuccess = false;
                    _apiResponse.ErrorMessages.Add("Subscription required to view this content.");
                    return StatusCode(StatusCodes.Status403Forbidden, _apiResponse);
                }

                var content = await _contentRepository.GetAsync(c => c.Id == contentId, tracked: false);

                if (content == null)
                {
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.IsSuccess = false;
                    _apiResponse.ErrorMessages.Add($"Content with ID {contentId} not found.");
                    return NotFound(_apiResponse);
                }

                _apiResponse.Result = _mapper.Map<ContentDTO>(content);
                _apiResponse.StatusCode = HttpStatusCode.OK;
                return Ok(_apiResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while checking subscription or fetching content");
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.ErrorMessages.Add(ex.Message);
                _apiResponse.IsSuccess = false;
                return BadRequest(_apiResponse);
            }
        }



        [HttpGet("getVideoUrl/{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetVideoUrl(int id)
        {
            try
            {
                _logger.LogInformation($"Getting Content List with id:{id}");
                if (id == 0)
                {
                    string message = "id should not be empty or zero";
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.ErrorMessages.Add(message);
                    _apiResponse.IsSuccess = false;
                    _logger.LogError(message);
                    return BadRequest(_apiResponse);
                }
                var content = await _contentRepository.GetAsync(c => c.Id == id, tracked: false);
                if (content == null || string.IsNullOrEmpty(content.VideoUrl))
                {
                    string message = "Video not found";
                    _logger.LogError(message);
                    _apiResponse.IsSuccess = false;
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add(message);
                    return NotFound(_apiResponse);
                }

                var videoPath = $"/api/content/streamVideo/{id}";
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.Result = videoPath;
                return Ok(_apiResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                _apiResponse.IsSuccess = false;
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.ErrorMessages.Add(ex.Message);
                return StatusCode(500, _apiResponse);
            }
        }

        [HttpGet("streamVideo/{id:int}")]
        [ProducesResponseType(StatusCodes.Status206PartialContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> StreamVideo(int id)
        {
            try
            {
                _logger.LogInformation($"Getting Content List with id:{id}");
                if (id == 0)
                {
                    string message = "id should not be empty or zero";
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.ErrorMessages.Add(message);
                    _apiResponse.IsSuccess = false;
                    _logger.LogError(message);
                    return BadRequest(_apiResponse);
                }
                var content = await _contentRepository.GetAsync(c => c.Id == id, tracked: false);
                if (content == null || string.IsNullOrEmpty(content.VideoUrl))
                {
                    string message = "Video not found";
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add(message);
                    _apiResponse.IsSuccess = false;
                    _logger.LogError(message);
                    return NotFound("Video not found");
                }

                var rangeHeader = Request.Headers["Range"].ToString();
                var (videoStream, mimeType, totalLength, start, end) = await _videoService.GetVideoStreamAsync(content.VideoUrl, rangeHeader);

                if (videoStream == null)
                {
                    string message = "Video stream not available";
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add(message);
                    _apiResponse.IsSuccess = false;
                    _logger.LogError(message);
                    return NotFound(_apiResponse);
                }

                Response.StatusCode = (int)HttpStatusCode.PartialContent;
                Response.ContentType = mimeType ?? "video/mp4";
                Response.Headers.Add("Content-Range", $"bytes {start}-{end}/{totalLength}");
                Response.Headers.Add("Accept-Ranges", "bytes");
                Response.ContentLength = end - start + 1;

                await videoStream.CopyToAsync(Response.Body);
                await Response.Body.FlushAsync();
                await videoStream.DisposeAsync();
                return new EmptyResult();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.ErrorMessages.Add(ex.Message);
                _apiResponse.IsSuccess = false;
                return BadRequest(_apiResponse);
            }
        }

        [HttpPost("create")]
        [RequestSizeLimit(2073741824)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> CreateContent([FromForm] ContentCreateDTO contentCreateDTO)
        {
            try
            {
                _logger.LogInformation("creating content file....");
                if (contentCreateDTO == null || !ModelState.IsValid)
                {
                    _apiResponse.StatusCode = HttpStatusCode.BadGateway;
                    _apiResponse.ErrorMessages.Add("Fields cannot be null");
                    return BadRequest(_apiResponse);
                }

                if (contentCreateDTO.VideoFile == null || contentCreateDTO.ThumbnailFile == null || contentCreateDTO.VideoFile.Length == 0 || contentCreateDTO.ThumbnailFile.Length == 0)
                {
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.ErrorMessages.Add("VideoFile or Thumbnail is required");

                    return BadRequest(_apiResponse);

                }

                //creating filenames

                string videoFileName = Guid.NewGuid().ToString() + Path.GetExtension(contentCreateDTO.VideoFile.FileName);
                string thumbnailFileName = Guid.NewGuid().ToString() + Path.GetExtension(contentCreateDTO.ThumbnailFile.FileName);

                string videoPath = @"wwwroot\Videos\" + videoFileName;
                string thumbnailPath = @"wwwroot\Thumbnails\" + thumbnailFileName;

                string directoryLocation;

                directoryLocation = Path.Combine(Directory.GetCurrentDirectory(), videoPath);

                FileInfo file1 = new FileInfo(directoryLocation);

                if (file1.Exists)
                {
                    file1.Delete();
                }

                //uploading videofile
                using (var stream = new FileStream(directoryLocation, FileMode.Create))
                {
                    await contentCreateDTO.VideoFile.CopyToAsync(stream);
                }
                _logger.LogInformation("uploading video file");

                directoryLocation = Path.Combine(Directory.GetCurrentDirectory(), thumbnailPath);
                FileInfo file2 = new FileInfo(directoryLocation);

                if (file2.Exists)
                {
                    file2.Delete();
                }

                //uploading thumbnail file
                using (var stream = new FileStream(directoryLocation, FileMode.Create))
                {
                    await contentCreateDTO.ThumbnailFile.CopyToAsync(stream);
                }
                _logger.LogInformation("uploading thumbnail file");


                var baseUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host.Value}{HttpContext.Request.PathBase.Value}";

                var content = _mapper.Map<Content>(contentCreateDTO);

                content.VideoUrl = $"{baseUrl}/Videos/{videoFileName}";
                content.ThumbnailUrl = $"{baseUrl}/Thumbnails/{thumbnailFileName}";

                var responseContentObj = await _contentRepository.CreateAsync(content);

                _apiResponse.IsSuccess = true;
                _apiResponse.StatusCode = HttpStatusCode.Created;
                _apiResponse.Result = _mapper.Map<ContentDTO>(responseContentObj);

                return Ok(_apiResponse);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                _apiResponse.IsSuccess = false;
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.ErrorMessages.Add(ex.Message);
                return BadRequest(_apiResponse);
            }
        }

        [HttpDelete("delete/{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> DeleteContent(int id)
        {
            try
            {
                if (id == 0) {
                    string message = "id should not be empty or zero";
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.ErrorMessages.Add(message);
                    _apiResponse.IsSuccess = false;
                    _logger.LogError(message);
                    return BadRequest(_apiResponse);
                }
                Content content = await _contentRepository.GetAsync(c => c.Id == id, tracked: false);
                if (content == null)
                {
                    string message = $"content with id: {id} id not found";
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add(message);
                    _apiResponse.IsSuccess = false;
                    _logger.LogError(message);
                    return NotFound(_apiResponse);
                }
                await _contentRepository.DeleteAsync(content);
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.IsSuccess = true;
                return Ok(_apiResponse);
            }
            catch (Exception ex) {
                _logger.LogError(ex.Message);
                _apiResponse.IsSuccess = false;
                _apiResponse.ErrorMessages.Add(ex.Message);
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                return BadRequest(_apiResponse);
            }
        }
    }
}
