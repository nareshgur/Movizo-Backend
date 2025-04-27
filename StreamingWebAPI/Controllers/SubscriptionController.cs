using AutoMapper;
using Azure;
using Microsoft.AspNetCore.Mvc;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.ContentDTOS;
using StreamingWebAPI.Models.DTO.NotificationDTOS;
using StreamingWebAPI.Models.DTO.PlanDTOS;
using StreamingWebAPI.Models.DTO.SubscriptionDTOS;
using StreamingWebAPI.Repository;
using StreamingWebAPI.Repository.IRepository;
using System.Net;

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
                return BadRequest(apiResponse);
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
        public async Task<ActionResult<ApiResponse>> CreatePlan([FromBody] SubscriptionCreateDTO createDto)
        {
            try
            {
                if (createDto == null)
                {
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.ErrorMessages.Add("Invalid plan data.");
                    return _apiResponse;
                }

                var subscription = _mapper.Map<Subscription>(createDto);
                var createdPlan = await _subscriptionRepository.CreateAsync(subscription);

                _apiResponse.StatusCode = HttpStatusCode.Created;
                _apiResponse.Result = _mapper.Map<SubscriptionDTO>(createdPlan);
                _logger.LogInformation("Plan created successfully.");

                return CreatedAtAction(nameof(GetSubscriptionById), new { id = createdPlan.Id }, _apiResponse);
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
                var subscriptions = await _subscriptionRepository.GetAllAsync(u => u.UserId == UserId);
                if (subscriptions == null)
                {
                    string message = $"content with id: {UserId} id not found";
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add(message);
                    _apiResponse.IsSuccess = false;
                    _logger.LogError(message);
                    return NotFound(_apiResponse);
                }
                foreach (var subscription in subscriptions)
                {
                    await _subscriptionRepository.DeleteAsync(subscription);
                }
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
                }


                var subscription = await _subscriptionRepository.GetAsync(u => u.UserId == id);
                if (subscription == null)
                {
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add($"Subscription with id {id} not found.");
                    return NotFound(_apiResponse);
                }

                _mapper.Map(updateDTO, subscription);
                //var updatedObj = await 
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
    }
}
