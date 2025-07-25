using AutoMapper;
using Azure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.ContentDTOS;
using StreamingWebAPI.Models.DTO.NotificationDTOS;
using StreamingWebAPI.Models.DTO.PlanDTOS;
using StreamingWebAPI.Models.DTO.SubscriptionDTOS;
using StreamingWebAPI.Repository;
using StreamingWebAPI.Repository.IRepository;
using System.Net;
using System.Security.Claims;

namespace StreamingWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubscriptionController : ControllerBase
    {
        private readonly ISubscriptionRepository _subscriptionRepository;
        private readonly ApiResponse _apiResponse;
        private readonly ILogger _logger;
        private readonly IMapper _mapper;

        public SubscriptionController(ILogger logger, ISubscriptionRepository subscriptionRepository, IMapper mapper)
        {
            _apiResponse = new();
            _logger = logger;
            _subscriptionRepository = subscriptionRepository;
            _mapper = mapper;
        }


        [HttpGet("all")]
        public async Task<ActionResult> GetAllSubScriptions()
        {
            var apiResponse = new ApiResponse();
            try
            {
                _logger.LogInformation("Getting All Subscriptions");
                IEnumerable<Subscription> subscriptions = await _subscriptionRepository.GetAllAsync();

                apiResponse.IsSuccess = true;
                apiResponse.StatusCode = HttpStatusCode.OK;
                apiResponse.Result = _mapper.Map<IEnumerable<SubscriptionDTO>>(subscriptions);
                _logger.LogInformation("Subscription List Retrieved successfully");
                return Ok(apiResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                apiResponse.IsSuccess = false;
                apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                apiResponse.ErrorMessages.Add(ex.Message);
                return StatusCode((int)HttpStatusCode.InternalServerError, apiResponse);
            }
        }


        [HttpGet("subscriptionById/{id:int}")]
        public async Task<ActionResult<ApiResponse>> GetSubscriptionById(int id)
        {
            try
            {
                _logger.LogInformation($"Fetching Subscription List with Id : {id}");
                if (id == 0)
                {
                    string message = "id should not be emptry or zero";
                    _logger.LogError(message);
                    _apiResponse.IsSuccess = false;
                    _apiResponse.ErrorMessages.Add(message);
                    _apiResponse.StatusCode = System.Net.HttpStatusCode.BadRequest;
                    return BadRequest(_apiResponse);
                }
                var result = await _subscriptionRepository.GetAsync(u => u.Id == id, tracked: true, "User,Plan");
                if (result == null)
                {
                    string message = $"content with id: {id} id not found";
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add(message);
                    _apiResponse.IsSuccess = false;
                    _logger.LogError(message);
                    return NotFound(_apiResponse);
                }
                _apiResponse.IsSuccess = true;
                _apiResponse.Result = _mapper.Map<SubscriptionDTO>(result);
                _apiResponse.StatusCode = System.Net.HttpStatusCode.OK;
                _logger.LogInformation($"Succesfully Retrived the data with id{id}");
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

        [HttpGet("getSubscriptionsByUserId/{UserId}")]
        public async Task<ActionResult<ApiResponse>> GetByUserId(string UserId)
        {
            try
            {
                _logger.LogInformation($"Fetching Subscription List with userId : {UserId}");
                if (String.IsNullOrEmpty(UserId) || UserId == "0")
                {
                    string message = "id should not be emptry or zero";
                    _logger.LogError(message);
                    _apiResponse.IsSuccess = false;
                    _apiResponse.ErrorMessages.Add(message);
                    _apiResponse.StatusCode = System.Net.HttpStatusCode.BadRequest;
                    return BadRequest(_apiResponse);
                }
                var result = await _subscriptionRepository.GetAsync(u => u.UserId == UserId, tracked: true, "User,Plan");
                if (result == null)
                {
                    string message = $"content with id: {UserId} id not found";
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add(message);
                    _apiResponse.IsSuccess = false;
                    _logger.LogError(message);
                    return NotFound(_apiResponse);
                }
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.Result = _mapper.Map<SubscriptionDTO>(result);
                _logger.LogInformation($"Data Retrieved succesfully for User with id:{UserId}");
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



        [HttpPost("CreateSubscription")]
        public async Task<ActionResult<ApiResponse>> CreateSubscription([FromBody] SubscriptionCreateDTO createDto)
        {
            try
            {
                if (createDto == null)
                {
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.ErrorMessages.Add("Invalid plan data.");
                    return BadRequest(_apiResponse);
                }

                var subscription = _mapper.Map<Subscription>(createDto);
                var createdSubscription = await _subscriptionRepository.CreateAsync(subscription);

                _apiResponse.StatusCode = HttpStatusCode.Created;
                _apiResponse.Result = _mapper.Map<SubscriptionDTO>(createdSubscription);
                _logger.LogInformation("Subscription created successfully.");

                return CreatedAtAction(nameof(GetSubscriptionById), new { id =createdSubscription.Id }, _apiResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.ErrorMessages.Add(ex.Message);
                return BadRequest(_apiResponse);
            }
        }


        [HttpDelete("DeleteSubscription/{UserId}")]
        public async Task<ActionResult<ApiResponse>> DeleteByUserId(string UserId)
        {
            try
            {
                _logger.LogInformation($"Deleting Subscription List with userId : {UserId}");
                if (String.IsNullOrEmpty(UserId) || UserId == "0")
                {
                    string message = "id should not be emptry or zero";
                    _logger.LogError(message);
                    _apiResponse.IsSuccess = false;
                    _apiResponse.ErrorMessages.Add(message);
                    _apiResponse.StatusCode = System.Net.HttpStatusCode.BadRequest;
                    return BadRequest(_apiResponse);
                }
                var subscriptions = await _subscriptionRepository.GetAsync(u => u.UserId == UserId);
                if (subscriptions == null)
                {
                    string message = $"content with id: {UserId} id not found";
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add(message);
                    _apiResponse.IsSuccess = false;
                    _logger.LogError(message);
                    return NotFound(_apiResponse);
                }
                    await _subscriptionRepository.DeleteAsync(subscriptions);
                _apiResponse.StatusCode = HttpStatusCode.OK;
                //_apiResponse.Result = _mapper.Map<SubscriptionDTO>(result);
                _logger.LogInformation($"Subscriptions succesfully Deleted for User with id:{UserId}");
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

        [HttpPut("UpdateSubscriptionByUserId/{id}")]
        public async Task<ActionResult<ApiResponse>> UpdateSubscriptionByUserId(string id, [FromBody] SubscriptionUpdateDTO updateDTO)
        {
            try
            {
                if (updateDTO == null || updateDTO.UserId != id)
                {
                    _apiResponse.IsSuccess = false;
                    _apiResponse.ErrorMessages.Add("Cant able to fetch the record");
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    return BadRequest(_apiResponse);
                }


                var subscription = await _subscriptionRepository.GetAsync(u => u.UserId == id);
                if (subscription == null)
                {
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add($"Subscription with id {id} not found.");
                    return NotFound(_apiResponse);
                }

                _mapper.Map(updateDTO, subscription);
             
                var updatedObj =await _subscriptionRepository.UpdateSubscription(subscription);
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.Result = _mapper.Map<SubscriptionDTO>(subscription);
                _logger.LogInformation($"Subscription with id {id} updated successfully.");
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

        [HttpPut("UpdateSubscription/{id}")]
        public async Task<ActionResult<ApiResponse>> UpdateSubscriptionById(int id, [FromBody] SubscriptionUpdateDTO updateDTO)
        {
            try
            {
                if (updateDTO == null || updateDTO.Id!= id)
                {
                    _apiResponse.IsSuccess = false;
                    _apiResponse.ErrorMessages.Add("Cant able to fetch the record");
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    return BadRequest(_apiResponse);
                }


                var subscription = await _subscriptionRepository.GetAsync(u => u.Id == id);
                if (subscription == null)
                {
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add($"Subscription with id {id} not found.");
                    return NotFound(_apiResponse);
                }

                _mapper.Map(updateDTO, subscription);
                //var updatedObj = await 
                var updatedObj = await _subscriptionRepository.UpdateSubscription(subscription);
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.Result = _mapper.Map<SubscriptionDTO>(subscription);
                _logger.LogInformation($"Subscription with id {id} updated successfully.");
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

        [Authorize]
        [HttpGet("details")]
        public async Task<ActionResult<ApiResponse>> GetSubscriptionDetails()
        {

            var apiResponse = new ApiResponse();

            try
            {
                _logger.LogInformation("Fetching active subscription for the logged-in user");

                var userId = User.Claims.FirstOrDefault(c => c.Type == "userId")?.Value
           ?? User.Claims.FirstOrDefault(c => c.Type.Contains("nameidentifier"))?.Value
           ?? User.Claims.FirstOrDefault(c => c.Type == "sub")?.Value
           ?? User.Identity?.Name;
                if (string.IsNullOrEmpty(userId))
                {
                    string message = "User not authenticated.";
                    _logger.LogError(message);
                    apiResponse.IsSuccess = false;
                    apiResponse.StatusCode = HttpStatusCode.Unauthorized;
                    apiResponse.ErrorMessages.Add(message);
                    return Unauthorized(apiResponse);
                }

                var subscription = await _subscriptionRepository.GetLatestSubscriptionAsync(userId);

                if (subscription == null)
                {
                    string message = "No active subscription found for the user.";
                    _logger.LogWarning(message);
                    apiResponse.IsSuccess = false;
                    apiResponse.StatusCode = HttpStatusCode.NotFound;
                    apiResponse.ErrorMessages.Add(message);
                    return NotFound(apiResponse);
                }

                var subscriptionDetailsDto = _mapper.Map<SubscriptionDetailsDTO>(subscription);

                apiResponse.IsSuccess = true;
                apiResponse.StatusCode = HttpStatusCode.OK;
                apiResponse.Result = subscriptionDetailsDto;

                _logger.LogInformation($"Successfully retrieved subscription details for user: {userId}");
                return Ok(apiResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching subscription details");
                apiResponse.IsSuccess = false;
                apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                apiResponse.ErrorMessages.Add(ex.Message);
                return StatusCode((int)HttpStatusCode.InternalServerError, apiResponse);
            }
        }
       


    }
}
