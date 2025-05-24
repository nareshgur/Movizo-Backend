using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StreamingWebAPI.Models;
using StreamingWebAPI.Repository.IRepository;
using System.Net;
using StreamingWebAPI.Repository;
using StreamingWebAPI.Models.DTO.AuthDTOS;
using Microsoft.AspNetCore.Http.HttpResults;
using StreamingWebAPI.Models.DTO.ApplicationUserDTOS;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Azure.Core;
using StreamingWebAPI.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace StreamingWebAPI.Controllers
{
    [Route("api/Auth")]
    [ApiController]
    public class AuthController : Controller
    {
        private readonly IAuthRepository _authRepository;
        protected ApiResponse _apiResponse;
        private readonly ILogger _logger;
        private readonly IMapper _mapper;
        public AuthController(IAuthRepository authRepository, ILogger logger, IMapper mapper)
        {
            _authRepository = authRepository;
            _apiResponse = new();
            _logger = logger;
            _mapper = mapper;
        }

        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Register([FromBody] RegistrationRequestDTO model)
        {
            bool ifUserNameUnique = _authRepository.IsUniqueUser(model.UserName);
            bool ifUserEmailUnique = _authRepository.IsUniqueUser(model.Email);

            if (!ifUserNameUnique)
            {
                string message = "Username already exists";
                _logger.LogError(message);
                _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                _apiResponse.IsSuccess = false;
                _apiResponse.ErrorMessages.Add(message);
                return BadRequest(_apiResponse);
            }

            if (!ifUserEmailUnique)
            {
                string message = "Email already exists";
                _logger.LogError(message);
                _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                _apiResponse.IsSuccess = false;
                _apiResponse.ErrorMessages.Add(message);
                return BadRequest(_apiResponse);
            }


            if (model.Role != RolesDTO.User && model.Role != RolesDTO.ContentCreator)
            {
                string message = $"unable the create the user with {model.Role} role";
                _logger.LogError(message);
                _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                _apiResponse.IsSuccess = false;
                _apiResponse.ErrorMessages.Add(message);
                return BadRequest(_apiResponse);
            }

            ApiResponse response = await _authRepository.Register(model);
            if (response.IsSuccess) { 
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }
        }

        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO model)
        {
            var tokenDto = await _authRepository.Login(model);

            if (tokenDto == null || string.IsNullOrEmpty(tokenDto.AccessToken))
            {
                string message = "Username or password is incorrect";
                _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                _apiResponse.IsSuccess = false;
                _apiResponse.ErrorMessages.Add(message);
                return BadRequest(_apiResponse);
            }

            _apiResponse.StatusCode = HttpStatusCode.OK;
            _apiResponse.Result = tokenDto;
            return Ok(_apiResponse);
        }

        [Authorize]
        [HttpGet("fetchUserDetails")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse>> GetUserDetailsByToken()
        {
            try
            {
                _logger.LogInformation($"Getting User Details with token");
                var tokenHandler = new JwtSecurityTokenHandler();
                string token = Request.Headers.Authorization.ToString().Split(" ")[1];
                var jwt = tokenHandler.ReadJwtToken(token);
                var userId = jwt?.Claims?.FirstOrDefault(u => u.Type == JwtRegisteredClaimNames.Sub)?.Value;
                
                /*
                /////another method
                //var userClaim = User?.FindFirst(ClaimTypes.Name);
                //if (userClaim == null || string.IsNullOrEmpty(userClaim.Value))
                //{
                //    string message = "user name claim is missing or invalid in token.";
                //    _apiResponse.StatusCode = HttpStatusCode.Unauthorized;
                //    _apiResponse.ErrorMessages.Add(message);
                //    _apiResponse.IsSuccess = false;
                //    _logger.LogError(message);
                //    return Unauthorized(_apiResponse);
                //}
                //string userName = userClaim.Value;
                */

                if (userId == null)
                {
                    string message = "user id should not be empty or zero";
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.ErrorMessages.Add(message);
                    _apiResponse.IsSuccess = false;
                    _logger.LogError(message);
                    return BadRequest(_apiResponse);
                }
                ApplicationUser user = await _authRepository.GetAsync(c => c.Id == userId, tracked: false);
                if (user == null)
                {
                    string message = $"user with user id: {userId} not found";
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add(message);
                    _apiResponse.IsSuccess = false;
                    _logger.LogError(message);
                    return NotFound(_apiResponse);
                }
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.Result = _mapper.Map<ApplicationUserDTO>(user);
                _logger.LogInformation($"Data Retrieved succesfully for user with id:{userId}");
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

        [HttpPost("refresh")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetNewTokenFromRefreshToken([FromBody] TokenDTO tokenDTO)
        {
            if (ModelState.IsValid)
            {
                var tokenDToResponse = await _authRepository.RefreshAccessToken(tokenDTO);
                if (tokenDToResponse == null || string.IsNullOrEmpty(tokenDToResponse.AccessToken))
                {
                    string message = "Token Invalid";
                    _logger.LogError(message);
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.IsSuccess = false;
                    _apiResponse.ErrorMessages.Add(message);
                    return BadRequest(_apiResponse);
                }
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.Result = tokenDToResponse;
                return Ok(_apiResponse);
            }
            else
            {
                string message = "Invalid Input";
                _logger.LogError(message);
                _apiResponse.IsSuccess = false;
                _apiResponse.ErrorMessages.Add(message);
                return BadRequest(_apiResponse);
            }
        }

        [HttpPost("revoke")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RevokeRefreshToken([FromBody] TokenDTO tokenDTO)
        {
            if (ModelState.IsValid)
            {
                await _authRepository.RevokeRefreshToken(tokenDTO);
                _apiResponse.StatusCode = HttpStatusCode.OK;
                return Ok(_apiResponse);
            }
            string message = "Invalid Input";
            _logger.LogError(message);
            _apiResponse.StatusCode = HttpStatusCode.BadRequest;
            _apiResponse.IsSuccess = false;
            _apiResponse.ErrorMessages.Add(message);
            return BadRequest(_apiResponse);
        }
    }
}
