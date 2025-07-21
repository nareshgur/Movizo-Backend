using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StreamingWebAPI.Models;
using System.Net;
using Microsoft.AspNetCore.Http.HttpResults;
using AutoMapper;
using StreamingWebAPI.Repository.IRepository;
using StreamingWebAPI.Repository;
using StreamingWebAPI.Constants;
//using StreamingWebAPI.Models.DTO.UserDTOS;
using StreamingWebAPI.Models.DTO.PlanDTOS;

namespace StreamingWebAPI.Controllers
{
    [Route("api/Plan")]
    [ApiController]
    public class PlanController : ControllerBase
    {
        private readonly IPlanRepository _planRepository;
        private readonly ApiResponse _apiResponse;
        private readonly ILogger _logger;
        private readonly IMapper _mapper;

        public PlanController(ILogger logger, IPlanRepository planRepository, IMapper mapper)
        {
            _apiResponse = new();
            _logger = logger;
            _planRepository = planRepository;
            _mapper = mapper;
        }


        [HttpGet("all")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse>> GetPlansList(int pageNumber = 1, int pageSize = 5)
        {
            try
            {
                _logger.LogInformation("Getting plans List");

                IEnumerable<Plan> plans = await _planRepository.GetAllAsync(null, pageNumber: pageNumber, pageSize: pageSize);

                _apiResponse.IsSuccess = true;
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.Result = _mapper.Map<IEnumerable<PlanDTO>>(plans);
                _logger.LogInformation("Plans List Retrieved successfully");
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

        //access to admin only for admin pannel
        [HttpGet("planById/{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse>> GetPlanById(int id)
        {
            try
            {
                _logger.LogInformation($"Getting plan of id:{id}");
                Plan plan = await _planRepository.GetAsync(u => u.Id == id, tracked: false);
                if (plan == null)
                {
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add($"plan with id: {id} id not found");
                    _logger.LogError($"plan with id: {id} id not found");
                    return NotFound(_apiResponse);
                }
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.Result = _mapper.Map<PlanDTO>(plan);
                _logger.LogInformation($"Data Retrieved succesfully for Plan with id:{id}");
                return _apiResponse;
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

        [HttpPost("create")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse>> CreatePlan([FromBody] PlanCreateDTO createDto)
        {
            try
            {
                if (createDto == null)
                {
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.ErrorMessages.Add("Invalid plan data.");
                    return _apiResponse;
                }

                var plan = _mapper.Map<Plan>(createDto);
                var createdPlan = await _planRepository.CreateAsync(plan);

                _apiResponse.StatusCode = HttpStatusCode.Created;
                _apiResponse.Result = _mapper.Map<PlanDTO>(createdPlan);
                _logger.LogInformation("Plan created successfully.");

                return CreatedAtAction(nameof(GetPlanById), new { id = createdPlan.Id }, _apiResponse);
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
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse>> UpdatePlan(int id, [FromBody] PlanUpdateDTO updateDto)
        {
            try
            {
                if (updateDto == null || id != updateDto.Id)
                {
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.ErrorMessages.Add("Invalid plan update data.");
                    return BadRequest(_apiResponse);
                }

                var planFromDb = await _planRepository.GetAsync(u => u.Id == id, tracked: true);
                if (planFromDb == null)
                {
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add($"Plan with id {id} not found.");
                    return NotFound(_apiResponse);
                }

                _mapper.Map(updateDto, planFromDb); // Map values into the tracked entity

                var updatedObj = await _planRepository.UpdatePlan(planFromDb);

                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.Result = _mapper.Map<PlanDTO>(updatedObj);
                _logger.LogInformation($"Plan with id {id} updated successfully.");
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
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse>> DeletePlan(int id)
        {
            try
            {
                var plan = await _planRepository.GetAsync(u => u.Id == id);
                if (plan == null)
                {
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add($"Plan with id {id} not found.");
                    return NotFound(_apiResponse);
                }

                await _planRepository.DeleteAsync(plan);

                _apiResponse.StatusCode = HttpStatusCode.NoContent;
                _logger.LogInformation($"Plan with id {id} deleted successfully.");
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
