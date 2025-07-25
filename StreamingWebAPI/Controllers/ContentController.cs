using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Security;
using StreamingWebAPI.Constants;
using StreamingWebAPI.Data;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.ContentDTOS;
using StreamingWebAPI.Repository;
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
        private readonly ISubscriptionRepository _subscriptionRepository ;
        private readonly IFfmpegService _ffmpegService ;
        private readonly ApplicationDbContext _dbContext;
        public ContentController(ILogger logger, IContentRepository contentRepository, IMapper mapper, IVideoService videoService,ApplicationDbContext dbContext,IFfmpegService ffmpegService,ISubscriptionRepository subscriptionRepository)
        {
            _apiResponse = new();
            _logger = logger;
            _contentRepository = contentRepository;
            _mapper = mapper;
            _videoService = videoService;
            _dbContext = dbContext;
            _ffmpegService = ffmpegService;
            _subscriptionRepository = subscriptionRepository;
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
                IEnumerable<Content> contents = await _contentRepository.GetAllAsync(pageNumber:pageNumber, pageSize:pageSize);
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.Result = _mapper.Map<ContentDTO>(contents);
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
        public async Task<IActionResult> GetVideoUrl(int id)
        {
            try
            {
                _logger.LogInformation($"Getting Content with id:{id}");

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

                if (content == null || string.IsNullOrEmpty(content.VideoUrl480))
                {
                    string message = "Video not found";
                    _logger.LogError(message);
                    _apiResponse.IsSuccess = false;
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add(message);
                    return NotFound(_apiResponse);
                }

                // This just returns the route for streaming (actual stream happens in streamVideo endpoint)
                var videoPath = $"/api/content/streamVideo/{id}?resolution=480p";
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
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> StreamVideo(int id, [FromQuery] string resolution, [FromQuery] string userId)
        {

                _logger.LogInformation($"[STREAM] Requested stream: userId={userId}, contentId={id}, resolution={resolution}");
            try
            {
                if (id == 0 || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(resolution))
                {
                    return BadRequest("Content ID, user ID, and resolution are required.");
                }

                var content = await _contentRepository.GetAsync(c => c.Id == id, tracked: false);
                if (content == null)
                {
                    return NotFound("Content not found.");
                }

                _logger.LogInformation($"Received userId: {userId}");
                _logger.LogInformation($"Checking subscription for userId: {userId} at UTC {DateTime.UtcNow}");

                var subscription = await _dbContext.Subscriptions
                    .Include(s => s.Plan)
                    .FirstOrDefaultAsync(s =>
                        s.UserId == userId &&
                        s.Status == Status.Active &&
                        s.StartDate <= DateTime.UtcNow &&
                        s.EndDate >= DateTime.UtcNow);

                if (subscription == null)
                {
                    _logger.LogWarning($"❌ No active subscription found for userId: {userId}");
                    return Forbid("No active subscription found.");
                }

                var allowedResolution = subscription.Plan?.Resolution?.ToLower();
                //switch (allowedResolution) {
                //    case "480":

                //}
                if (allowedResolution == null)
                {
                    _logger.LogWarning($"❌ Plan resolution missing for userId: {userId}, PlanId: {subscription.PlanId}");
                    return Forbid("Subscription plan resolution is not set.");
                }

                _logger.LogInformation($"✅ Active subscription found: PlanId={subscription.PlanId}, AllowedResolution={allowedResolution}, Requested={resolution.ToLower()}");

                int allowed = int.Parse(allowedResolution.Replace("p", ""));
                int requested = int.Parse(resolution.Replace("p", ""));

                if (requested > allowed)
                {
                    return StatusCode(403, $"Access denied. Your subscription allows up to {allowedResolution}.");
                }


                // Select the correct video URL
                string videoUrl = resolution switch
                {
                    "480" => content.VideoUrl480,
                    "720" => content.VideoUrl720,
                    "1080" => content.VideoUrl1080,
                    _ => null
                };

                if (string.IsNullOrEmpty(videoUrl))
                {
                    _logger.LogWarning($"❌ No video URL found for requested resolution: {resolution}");
                    return NotFound("Requested resolution not available.");
                }

                var rangeHeader = Request.Headers["Range"].ToString();
                var (videoStream, mimeType, totalLength, start, end) = await _videoService.GetVideoStreamAsync(videoUrl, rangeHeader);

                if (videoStream == null)
                {
                    _logger.LogWarning($"❌ Failed to get video stream for URL: {videoUrl}");
                    return NotFound("Video stream not available.");
                }

                // Return Partial Content (206)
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
                _logger.LogError(ex, "🔥 Error while streaming video.");
                return StatusCode(500, "Internal server error.");
            }
        }


        [HttpPost("create")]
        [RequestSizeLimit(2073741824)]
        public async Task<ActionResult<ApiResponse>> CreateContent([FromForm] ContentCreateDTO contentCreateDTO)
        {
            try
            {
                _logger.LogInformation("Creating content...");

                if (contentCreateDTO == null || !ModelState.IsValid)
                {
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.ErrorMessages.Add("Invalid input.");
                    return BadRequest(_apiResponse);
                }

                if (contentCreateDTO.VideoFile == null || contentCreateDTO.ThumbnailFile == null ||
                    contentCreateDTO.VideoFile.Length == 0 || contentCreateDTO.ThumbnailFile.Length == 0)
                {
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.ErrorMessages.Add("Video or thumbnail file is missing.");
                    return BadRequest(_apiResponse);
                }

                string videoFileName = Guid.NewGuid() + Path.GetExtension(contentCreateDTO.VideoFile.FileName);
                string thumbnailFileName = Guid.NewGuid() + Path.GetExtension(contentCreateDTO.ThumbnailFile.FileName);
                string baseFileName = Path.GetFileNameWithoutExtension(videoFileName);
                string extension = Path.GetExtension(videoFileName);

                string videosDir = Path.Combine("wwwroot", "Videos");
                string thumbnailsDir = Path.Combine("wwwroot", "Thumbnails");
                string fullVideoPath = Path.Combine(Directory.GetCurrentDirectory(), videosDir, videoFileName);
                string fullThumbnailPath = Path.Combine(Directory.GetCurrentDirectory(), thumbnailsDir, thumbnailFileName);

                using (var videoStream = new FileStream(fullVideoPath, FileMode.Create, FileAccess.Write, FileShare.Read))
                {
                    await contentCreateDTO.VideoFile.CopyToAsync(videoStream);
                    await videoStream.FlushAsync();
                }

                using (var thumbStream = new FileStream(fullThumbnailPath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
                {
                    await contentCreateDTO.ThumbnailFile.CopyToAsync(thumbStream);
                    await thumbStream.FlushAsync();
                }

                GC.Collect();
                GC.WaitForPendingFinalizers();

                string tempOutputDir = Path.Combine(Path.GetTempPath(), "StreamingTranscoded");
                if (!Directory.Exists(tempOutputDir)) Directory.CreateDirectory(tempOutputDir);

                var resolutions = new Dictionary<string, (string tempPath, string finalPath)>
        {
            { "480p", (Path.Combine(tempOutputDir, $"{baseFileName}_480p{extension}"), Path.Combine(videosDir, $"{baseFileName}_480p{extension}")) },
            { "720p", (Path.Combine(tempOutputDir, $"{baseFileName}_720p{extension}"), Path.Combine(videosDir, $"{baseFileName}_720p{extension}")) },
            { "1080p", (Path.Combine(tempOutputDir, $"{baseFileName}_1080p{extension}"), Path.Combine(videosDir, $"{baseFileName}_1080p{extension}")) }
        };

                foreach (var res in resolutions)
                {
                    var tempOutput = res.Value.tempPath;
                    var finalOutput = Path.Combine(Directory.GetCurrentDirectory(), res.Value.finalPath);

                    bool converted = await _ffmpegService.ConvertToResolutionAsync(fullVideoPath, tempOutput, res.Key);

                    _logger.LogWarning($"[FFmpeg] Conversion result for {res.Key}: {converted}");

                    if (!converted)
                    {
                        _logger.LogError($"FFmpeg failed for {res.Key}");
                        _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                        _apiResponse.ErrorMessages.Add($"Video conversion failed for {res.Key}");
                        return StatusCode(500, _apiResponse);
                    }

                    System.IO.File.Move(tempOutput, finalOutput, overwrite: true);
                }



                var baseUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host.Value}{HttpContext.Request.PathBase.Value}";
                var content = _mapper.Map<Content>(contentCreateDTO);

                content.ThumbnailUrl = $"{baseUrl}/Thumbnails/{thumbnailFileName}";
                content.VideoUrl480 = $"{baseUrl}/Videos/{baseFileName}_480p{extension}";
                content.VideoUrl720 = $"{baseUrl}/Videos/{baseFileName}_720p{extension}";
                content.VideoUrl1080 = $"{baseUrl}/Videos/{baseFileName}_1080p{extension}";

                var createdContent = await _contentRepository.CreateAsync(content);

                _apiResponse.IsSuccess = true;
                _apiResponse.StatusCode = HttpStatusCode.Created;
                _apiResponse.Result = _mapper.Map<ContentDTO>(createdContent);
                return Ok(_apiResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating content");
                _apiResponse.IsSuccess = false;
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.ErrorMessages.Add(ex.Message);
                return StatusCode(500, _apiResponse);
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

        [HttpGet("search")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> SearchContent(string searchTerm, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                _logger.LogInformation("Searching contents with term: {SearchTerm}", searchTerm);

                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.ErrorMessages.Add("Search term cannot be empty.");
                    return BadRequest(_apiResponse);
                }

                var lowerSearch = searchTerm.ToLower();

                var contents = await _contentRepository.GetAllAsync(
                    filter: c => c.Title.ToLower().Contains(lowerSearch) || c.Genre.ToLower().Contains(lowerSearch),
                    pageNumber: pageNumber,
                    pageSize: pageSize
                );

                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.Result = _mapper.Map<IEnumerable<ContentDTO>>(contents);
                return Ok(_apiResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during content search.");
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.ErrorMessages.Add(ex.Message);
                return StatusCode(500, _apiResponse);
            }
        }

    }
}
