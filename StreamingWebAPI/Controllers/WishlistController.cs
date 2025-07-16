using Microsoft.AspNetCore.Mvc;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.WishlistDTOS;
using StreamingWebAPI.Repository.IRepository;
using System.Net;

namespace StreamingWebAPI.Controllers
{
    [Route("api/Wishlist")]
    [ApiController]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistRepository _wishlistRepository;
        private readonly IContentRepository _contentRepository;
        private readonly IApplicationUserRepository _userRepository;
        private readonly ApiResponse _apiResponse;

        public WishlistController(
            IWishlistRepository wishlistRepository,
            IContentRepository contentRepository,
            IApplicationUserRepository userRepository)
        {
            _wishlistRepository = wishlistRepository;
            _contentRepository = contentRepository;
            _userRepository = userRepository;
            _apiResponse = new ApiResponse();
        }

        [HttpPost("add")]
        public async Task<ActionResult<ApiResponse>> AddToWishlist([FromBody] WishlistCreateDTO dto)
        {
            if (string.IsNullOrEmpty(dto.UserId) || dto.ContentId <= 0)
            {
                _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                _apiResponse.IsSuccess = false;
                _apiResponse.ErrorMessages.Add("Invalid user ID or content ID.");
                return BadRequest(_apiResponse);
            }

            if (await _wishlistRepository.ExistsAsync(dto.UserId, dto.ContentId))
            {
                _apiResponse.IsSuccess = false;
                _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                _apiResponse.ErrorMessages.Add("Item already exists in wishlist.");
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

            var wishlistItem = new Wishlist
            {
                UserId = dto.UserId,
                ContentId = dto.ContentId
            };

            await _wishlistRepository.CreateAsync(wishlistItem);
            _apiResponse.StatusCode = HttpStatusCode.OK;
            _apiResponse.IsSuccess = true;
            return Ok(_apiResponse);
        }

        [HttpDelete("remove")]
        public async Task<ActionResult<ApiResponse>> RemoveFromWishlist(string userId, int contentId)
        {
            var wishlistItem = await _wishlistRepository.GetByUserAndContentAsync(userId, contentId);

            if (wishlistItem == null)
            {
                _apiResponse.StatusCode = HttpStatusCode.NotFound;
                _apiResponse.IsSuccess = false;
                _apiResponse.ErrorMessages.Add("Item not found in wishlist.");
                return NotFound(_apiResponse);
            }

            await _wishlistRepository.DeleteAsync(wishlistItem);
            _apiResponse.StatusCode = HttpStatusCode.NoContent;
            _apiResponse.IsSuccess = true;
            return Ok(_apiResponse);
        }

        [HttpGet("getAll/{userId}")]
        public async Task<ActionResult<ApiResponse>> GetUserWishlist(string userId)
        {
            var wishlist = await _wishlistRepository.GetAllAsync(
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
