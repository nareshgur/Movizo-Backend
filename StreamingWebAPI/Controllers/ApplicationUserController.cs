using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StreamingWebAPI.Constants;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.ApplicationUserDTOS;
using StreamingWebAPI.Models.DTO.AuthDTOS;
using StreamingWebAPI.Models.DTO.ContentDTOS;
using StreamingWebAPI.Models.DTO.PlanDTOS;
using StreamingWebAPI.Repository;
using StreamingWebAPI.Repository.IRepository;
using System.Net;

namespace StreamingWebAPI.Controllers
{
    [Route("api/ApplicationUser")]
    [ApiController]
    public class ApplicationUserController : ControllerBase
    {
        private readonly IApplicationUserRepository _applicationUserRepository;
        protected ApiResponse _apiResponse;
        private readonly ILogger _logger;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher<ApplicationUser> _passwordHasher;
        public ApplicationUserController(IApplicationUserRepository applicationUserRepository, ILogger logger, IMapper mapper, IPasswordHasher<ApplicationUser> passwordHasher)
        {
            _applicationUserRepository = applicationUserRepository;
            _apiResponse = new();
            _logger = logger;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
        }

        [HttpGet("all")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse>> GetUsersList(int pageNumber = 1, int pageSize = 5)
        {
            try
            {
                _logger.LogInformation("Getting Users List");
                IEnumerable<ApplicationUser> users = await _applicationUserRepository.GetAllAsync(pageNumber: pageNumber, pageSize: pageSize);
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.Result = _mapper.Map<IEnumerable<ApplicationUserDTO>>(users);
                _logger.LogInformation("Users List Retrieved successfully");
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

        [HttpGet("userById/{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> GetUserById(string id)
        {
            try
            {
                _logger.LogInformation($"Getting User Details with id:{id}");
                if (string.IsNullOrWhiteSpace(id) || id == "0")
                {
                    string message = "id should not be empty or zero";
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.ErrorMessages.Add(message);
                    _apiResponse.IsSuccess = false;
                    _logger.LogError(message);
                    return BadRequest(_apiResponse);
                }
                ApplicationUser user = await _applicationUserRepository.GetAsync(c => c.Id == id, tracked: false);
                if (user == null)
                {
                    string message = $"user with id: {id} id not found";
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add(message);
                    _apiResponse.IsSuccess = false;
                    _logger.LogError(message);
                    return NotFound(_apiResponse);
                }
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.Result = _mapper.Map<ApplicationUserDTO>(user);
                _logger.LogInformation($"Data Retrieved succesfully for user with id:{id}");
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

        [HttpPut("update/{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse>> UpdateUser(string id, [FromBody] ApplicationUserUpdateDTO updateDto)
        {
            try
            {
                if (updateDto == null || id != updateDto.Id)
                {
                    string message = "Invalid user update data";
                    _logger.LogError(message);
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.ErrorMessages.Add(message);
                    _apiResponse.IsSuccess = false;
                    return BadRequest(_apiResponse);
                }

                ApplicationUser userFromDb = await _applicationUserRepository.GetAsync(u => u.Id == id, tracked: true);
                if (userFromDb == null)
                {
                    string message = $"User with id {id} not found.";
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add(message);
                    return NotFound(_apiResponse);
                }

                _mapper.Map(updateDto, userFromDb); // Map values into the tracked entity and track the changes 

                var updatedObj = await _applicationUserRepository.UpdateUser(userFromDb);                
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.Result = _mapper.Map<ApplicationUserDTO>(updatedObj);
                _logger.LogInformation($"User with id {id} updated successfully.");
                return Ok(_apiResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                var errorResponse = new ApiResponse
                {
                    StatusCode = HttpStatusCode.InternalServerError,
                    IsSuccess = false,
                    ErrorMessages = new List<string> { ex.Message }
                };
                return BadRequest(errorResponse);
            }
        }

        //forget password update password
        [HttpPut("update-password")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse>> UpdatePassword([FromBody] PasswordDTO passwordDTO)
        {
            try
            {
                _logger.LogInformation($"Getting User Details with id");
                if (passwordDTO.Id == null)
                {
                    string message = "user id should not be empty or zero";
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.ErrorMessages.Add(message);
                    _apiResponse.IsSuccess = false;
                    _logger.LogError(message);
                    return BadRequest(_apiResponse);
                }
                ApplicationUser user = await _applicationUserRepository.GetAsync(c => c.Id == passwordDTO.Id, tracked: false);
                if (user == null)
                {
                    string message = $"user with user id: {passwordDTO.Id} not found";
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add(message);
                    _apiResponse.IsSuccess = false;
                    _logger.LogError(message);
                    return NotFound(_apiResponse);
                }
                var isSamePassword = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, passwordDTO.Password) == PasswordVerificationResult.Success;
                if (isSamePassword)
                {
                    string message = "New password should not be the same as the old password";
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.ErrorMessages.Add(message);
                    _apiResponse.IsSuccess = false;
                    _logger.LogError(message);
                    return BadRequest(_apiResponse);
                }
                var result = await _applicationUserRepository.UpdatePassword(user,passwordDTO.Password);
                _apiResponse.Result = _mapper.Map<ApplicationUserDTO>(result);
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.IsSuccess = true;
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

        [HttpDelete("delete/{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> DeleteUser(string id)
        {
            try
            {
                if (id == null)
                {
                    string message = "id should not be empty";
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.ErrorMessages.Add(message);
                    _apiResponse.IsSuccess = false;
                    _logger.LogError(message);
                    return BadRequest(_apiResponse);
                }
                ApplicationUser user = await _applicationUserRepository.GetAsync(c => c.Id == id, tracked: false);
                if (user == null)
                {
                    string message = $"user with id: {id} not found";
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add(message);
                    _apiResponse.IsSuccess = false;
                    _logger.LogError(message);
                    return NotFound(_apiResponse);
                }
                await _applicationUserRepository.DeleteAsync(user);
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.IsSuccess = true;
                return Ok(_apiResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                _apiResponse.IsSuccess = false;
                _apiResponse.ErrorMessages.Add(ex.Message);
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                return BadRequest(_apiResponse);
            }
        }
    }
}
