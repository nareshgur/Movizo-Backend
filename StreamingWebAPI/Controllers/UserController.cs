using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StreamingWebAPI.Models.DTO;
using StreamingWebAPI.Models;
using System.Net;
using AutoMapper;
using StreamingWebAPI.Repository.IRepository;
using StreamingWebAPI.Repository;
using StreamingWebAPI.Helpers;

namespace StreamingWebAPI.Controllers
{
    [Route("api/User")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly ApiResponse _apiResponse;
        private readonly ILogger _logger;
        private readonly IMapper _mapper;
        public UserController(ILogger logger, IUserRepository userRepository, IMapper mapper)
        {
            _apiResponse = new();
            _logger = logger;
            _userRepository = userRepository;
            _mapper = mapper;
        }
        
        
        [HttpGet("all")]
        public async Task<ActionResult<ApiResponse>> GetUsersList(int pageNumber = 1, int pageSize = 5)
        {
            try
            {
                _logger.LogInformation("Getting users List");
                //don't retrieve details of admin
                IEnumerable<User> contents = await _userRepository.GetAllAsync(u => u.Role != RolesDTO.Admin, pageNumber: pageNumber, pageSize: pageSize);
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.Result = _mapper.Map<ContentDTO>(contents);
                _logger.LogInformation("Users List Retrieved successfully");
                return Ok(_apiResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.ErrorMessages.Add(ex.Message);
                return BadRequest(_apiResponse);
            }
        }

        //access to admin only for admin pannel
        [HttpGet("userById/{id:int}")]
        public async Task<ActionResult<ApiResponse>> GetContentById(int id)
        {
            try
            {
                _logger.LogInformation($"Getting users List with id:{id}");
                User content = await _userRepository.GetAsync(u => u.Id == id, tracked: false);
                if (content == null)
                {
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add($"user with id: {id} id not found");
                    _logger.LogError($"user with id: {id} id not found");
                }
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.Result = _mapper.Map<ContentDTO>(content);
                _logger.LogInformation($"Data Retrieved succesfully for User with id:{id}");
                return Ok(_apiResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.ErrorMessages.Add(ex.Message);
                return BadRequest(_apiResponse);
            }
        }

        [HttpPost("create")]
        public async Task<ActionResult<ApiResponse>> CreateUser([FromBody] UserDTO createDto)
        {
            try
            {
                if (createDto == null)
                {
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.ErrorMessages.Add("Invalid user data.");
                    return BadRequest(_apiResponse);
                }

                var user = _mapper.Map<User>(createDto);
                var createdUser = await _userRepository.CreateAsync(user);

                _apiResponse.StatusCode = HttpStatusCode.Created;
                _apiResponse.Result = _mapper.Map<ContentDTO>(createdUser);
                _logger.LogInformation("User created successfully.");
                return CreatedAtAction(nameof(GetContentById), new { id = createdUser.Id }, _apiResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.ErrorMessages.Add(ex.Message);
                return BadRequest(_apiResponse);
            }
        }

        [HttpPut("update/{id:int}")]
        public async Task<ActionResult<ApiResponse>> UpdateUser(int id, [FromBody] UserDTO updateDto)
        {
            try
            {
                if (updateDto == null || id != updateDto.Id)
                {
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.ErrorMessages.Add("Invalid user update data.");
                    return BadRequest(_apiResponse);
                }

                var userFromDb = await _userRepository.GetAsync(u => u.Id == id, tracked: true);
                if (userFromDb == null)
                {
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add($"User with id {id} not found.");
                    return NotFound(_apiResponse);
                }

                _mapper.Map(updateDto, userFromDb);
                await _userRepository.UpdateAsync(userFromDb);

                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.Result = _mapper.Map<ContentDTO>(userFromDb);
                _logger.LogInformation($"User with id {id} updated successfully.");
                return Ok(_apiResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.ErrorMessages.Add(ex.Message);
                return BadRequest(_apiResponse);
            }
        }

        [HttpDelete("delete/{id:int}")]
        public async Task<ActionResult<ApiResponse>> DeleteUser(int id)
        {
            try
            {
                var user = await _userRepository.GetAsync(u => u.Id == id);
                if (user == null)
                {
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add($"User with id {id} not found.");
                    return NotFound(_apiResponse);
                }

                await _userRepository.DeleteAsync(user);

                _apiResponse.StatusCode = HttpStatusCode.NoContent;
                _logger.LogInformation($"User with id {id} deleted successfully.");
                return Ok(_apiResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.ErrorMessages.Add(ex.Message);
                return BadRequest(_apiResponse);
            }
        }


    }
}
