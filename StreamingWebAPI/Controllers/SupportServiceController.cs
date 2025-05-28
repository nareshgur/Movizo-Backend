using System.Net;
using AutoMapper;
//using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

//using Microsoft.AspNetCore.Mvc;
using StreamingWebAPI.Data;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.SupportServiceDTOS;
using StreamingWebAPI.Repository.IRepository;

namespace StreamingWebAPI.Controllers
{
    [Route("/api/support")]
    [ApiController]
    public class SupportServiceController : ControllerBase
    {
        private readonly ApiResponse _apiResponse;
        private readonly ILogger _logger;
        private readonly IMapper _mapper;
        private readonly IApplicationUserRepository _userRepository;
        private readonly ApplicationDbContext _context;
        private readonly IVerificationRepository _verificationRepository;


        public SupportServiceController(ILogger logger, IMapper mapper, IVerificationRepository verificationRepository, IApplicationUserRepository userRepository)
        {
            _apiResponse = new ApiResponse();
            _logger = logger;
            _mapper = mapper;
            _verificationRepository = verificationRepository;
            _userRepository = userRepository;
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse>> SendEmail([FromBody] SupportServiceCreateDTO supportServiceCreateDTO)
        {
            try
            {
                if (supportServiceCreateDTO == null || !ModelState.IsValid)
                {
                    _apiResponse.StatusCode = System.Net.HttpStatusCode.BadRequest;
                    _apiResponse.IsSuccess = false;
                    _apiResponse.ErrorMessages.Add("Object cannot be null");

                    return BadRequest(_apiResponse);
                }

                ApplicationUser existingUser = await _userRepository.GetAsync(user => user.Email == supportServiceCreateDTO.Email, tracked: false);
                if (existingUser == null)
                {
                    _apiResponse.IsSuccess = false;
                    _apiResponse.StatusCode = System.Net.HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add("User not found with the email");

                    return NotFound(_apiResponse);
                }

                var supportModel = _mapper.Map<SupportService>(supportServiceCreateDTO);

                var result = await _context.SupportServices.AddAsync(supportModel);

                SupportServiceDTO model = _mapper.Map<SupportServiceDTO>(result);

                Console.WriteLine(model);

                // send email using smtp without any otp validation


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

    }
}
