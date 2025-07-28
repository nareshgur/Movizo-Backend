using Microsoft.AspNetCore.Mvc;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.LikedMoviesDTOS;
using StreamingWebAPI.Repository.IRepository;
using System.Net;

namespace StreamingWebAPI.Controllers
{
    [Route("api/LikedMovie")]
    [ApiController]
    public class LikedMovieController : ControllerBase
    {
        private readonly ILikedMovieRepository _likedMovieRepository;
        private readonly IContentRepository _contentRepository;
        private readonly IApplicationUserRepository _userRepository;
        private readonly ApiResponse _apiResponse;

        public LikedMovieController(
            ILikedMovieRepository likedMovieRepository,
            IContentRepository contentRepository,
            IApplicationUserRepository userRepository)
        {
            _likedMovieRepository = likedMovieRepository;
            _contentRepository = contentRepository;
            _userRepository = userRepository;
            _apiResponse = new ApiResponse();
        }

        [HttpPost("add")]
        public async Task<ActionResult<ApiResponse>> AddToLikedMovies([FromBody] LikedMovieCreateDTO dto)
        {
            if (string.IsNullOrEmpty(dto.UserId) || dto.ContentId <= 0)
            {
                _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                _apiResponse.IsSuccess = false;
                _apiResponse.ErrorMessages.Add("Invalid user ID or content ID.");
                return BadRequest(_apiResponse);
            }

            if (await _likedMovieRepository.ExistsAsync(dto.UserId, dto.ContentId))
            {
                _apiResponse.IsSuccess = false;
                _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                _apiResponse.ErrorMessages.Add("Item already exists in LikedMovies.");
                return BadRequest(_apiResponse);
            }

            // Optional: Check if the content or user exists before adding
            var content = await _contentRepository.GetAsync(c => c.Id == dto.ContentId, tracked: false);
            var user = await _userRepository.GetAsync(u => u.Id == dto.UserId, tracked: false);

            if (content == null || user == null)
            {
                _apiResponse.StatusCode = HttpStatusCode.NotFound;
                _apiResponse.IsSuccess = false;
                _apiResponse.ErrorMessages.Add("User or content not found.");
                return NotFound(_apiResponse);
            }

            var likedMovieItem = new LikedMovie
            {
                UserId = dto.UserId,
                ContentId = dto.ContentId
            };

            await _likedMovieRepository.CreateAsync(likedMovieItem);
            _apiResponse.StatusCode = HttpStatusCode.OK;
            _apiResponse.IsSuccess = true;
            return Ok(_apiResponse);
        }

        [HttpDelete("remove")]
        public async Task<ActionResult<ApiResponse>> RemoveFromLikedMovies(string userId, int contentId)
        {
            var likedMovieItem = await _likedMovieRepository.GetByUserAndContentAsync(userId, contentId);

            if (likedMovieItem == null)
            {
                _apiResponse.StatusCode = HttpStatusCode.NotFound;
                _apiResponse.IsSuccess = false;
                _apiResponse.ErrorMessages.Add("Item not found in wishlist.");
                return NotFound(_apiResponse);
            }

            await _likedMovieRepository.DeleteAsync(likedMovieItem);
            _apiResponse.StatusCode = HttpStatusCode.NoContent;
            _apiResponse.IsSuccess = true;
            return Ok(_apiResponse);
        }

        [HttpGet("getAll/{userId}")]
        public async Task<ActionResult<ApiResponse>> GetUserLikedMovies(string userId)
        {
            var wishlist = await _likedMovieRepository.GetAllAsync(
                filter: w => w.UserId == userId,
                includedProperties: "Content"
            );

            _apiResponse.StatusCode = HttpStatusCode.OK;
            _apiResponse.Result = wishlist;
            _apiResponse.IsSuccess = true;
            return Ok(_apiResponse);
        }
    }
}
