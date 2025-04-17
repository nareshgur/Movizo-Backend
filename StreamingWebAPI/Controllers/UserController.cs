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
        
        //access to admin only for admin pannel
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
    }
}
