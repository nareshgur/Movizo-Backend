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


        public SupportServiceController(ILogger logger, IMapper mapper, IVerificationRepository verificationRepository, IApplicationUserRepository userRepository, ApplicationDbContext context)
        {
            _apiResponse = new ApiResponse();
            _logger = logger;
            _mapper = mapper;
            _verificationRepository = verificationRepository;
            _userRepository = userRepository;
            _context = context;
        }

        [HttpPost("sendEmail")]
        public async Task<ActionResult<ApiResponse>> SendEmail([FromBody] SupportServiceCreateDTO supportServiceCreateDTO)
        {
            _logger.LogInformation($"The Send Email is called {supportServiceCreateDTO.UserId} ..... ");

            try
            {
                if (supportServiceCreateDTO == null || !ModelState.IsValid)
                {
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.IsSuccess = false;
                    _apiResponse.ErrorMessages.Add("Object cannot be null");

                    return BadRequest(_apiResponse);
                }

                ApplicationUser existingUser = await _userRepository.GetAsync(user => user.Email == supportServiceCreateDTO.Email, tracked: false);
                if (existingUser == null)
                {
                    _apiResponse.IsSuccess = false;
                    _apiResponse.StatusCode = HttpStatusCode.NotFound;
                    _apiResponse.ErrorMessages.Add("User not found with the email");

                    return NotFound(_apiResponse);
                }

                var supportModel = _mapper.Map<SupportService>(supportServiceCreateDTO);

                var result = await _context.SupportServices.AddAsync(supportModel);

                await _context.SaveChangesAsync();

                SupportServiceDTO model = _mapper.Map<SupportServiceDTO>(result.Entity);

                Console.WriteLine(model);

                // send email using smtp without any otp validation
                var message = "Your query is submitted successfully, Our team will reach out to you shortly...";
                await _verificationRepository.SendEmailFromSupportService(existingUser.Email, existingUser.FirstName, "Support Team", message);

                _logger.LogInformation($"Email sent successfully from support team {existingUser.Email}");

                _apiResponse.IsSuccess = true;
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.Result = model;

                return Ok(_apiResponse);



            }

            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                _apiResponse.IsSuccess = false;
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.ErrorMessages.Add(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, _apiResponse);
            }
           

        }

    }
}
