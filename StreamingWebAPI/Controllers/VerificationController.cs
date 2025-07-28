using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.VerificationDTOS;
using StreamingWebAPI.Repository.IRepository;
using System.Net;
using System.Text;

namespace StreamingWebAPI.Controllers
{
    [Route("api/Verification")]
    [ApiController]
    public class VerificationController : ControllerBase
    {
        private readonly IVerificationRepository _verificationRepository;
        private readonly IApplicationUserRepository _userRepository;
        private readonly ApiResponse _apiResponse;
        private readonly ILogger _logger;
        private readonly IMapper _mapper;
        public VerificationController(IVerificationRepository verificationRepository, IApplicationUserRepository userRepository, ILogger logger, IMapper mapper)
        {
            _apiResponse = new();
            _userRepository = userRepository;
            _verificationRepository = verificationRepository;
            _logger = logger;
            _mapper = mapper;
        }

        [HttpPost("sendOtp")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> SendOtp([FromBody] SendOtpRequest otpRequest)
        {
            try
            {
                // Log the raw body to understand payload mismatch
                Request.EnableBuffering(); // Allow reading the body multiple times
                using (var reader = new StreamReader(Request.Body, encoding: Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true))
                {
                    var rawBody = await reader.ReadToEndAsync();
                    Request.Body.Position = 0; // Reset position so model binding still works
                    _logger.LogInformation("Raw Request Body: {RawBody}", rawBody);
                }

                _logger.LogInformation("SendOtp endpoint called");

                if (otpRequest.Id == null && string.IsNullOrWhiteSpace(otpRequest.Email))
                {
                    string message = "No Id or Email provided to send OTP.";
                    _logger.LogWarning(message);
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.IsSuccess = false;
                    _apiResponse.ErrorMessages.Clear();
                    _apiResponse.ErrorMessages.Add(message);
                    return BadRequest(_apiResponse);
                }

                _logger.LogInformation("Fetching user from the database...");
                var user = otpRequest.Id != null
                    ? await _userRepository.GetAsync(u => u.Id == otpRequest.Id, tracked: false)
                    : await _userRepository.GetAsync(u => u.Email == otpRequest.Email, tracked: false);

                if (user == null)
                {
                    string message = "User not found.";
                    _logger.LogWarning(message);
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.IsSuccess = false;
                    _apiResponse.ErrorMessages.Clear();
                    _apiResponse.ErrorMessages.Add(message);
                    return BadRequest(_apiResponse);
                }

                _logger.LogInformation("Checking for existing OTP...");
                var existingOtp = await _verificationRepository.GetAsync(v => v.userId == user.Id);

                if (existingOtp != null && existingOtp.ExpiresAt >= DateTime.Now)
                {
                    string message = "An OTP has already been sent. Please wait before requesting a new one.";
                    _logger.LogWarning(message);
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.IsSuccess = false;
                    _apiResponse.ErrorMessages.Clear();
                    _apiResponse.ErrorMessages.Add(message);
                    return BadRequest(_apiResponse);
                }

                if (existingOtp != null)
                {
                    _logger.LogInformation("Deleting expired OTP...");
                    await _verificationRepository.DeleteAsync(existingOtp);
                }

                _logger.LogInformation("Generating new OTP and sending via email...");
                var newOtp = await _verificationRepository.GenerateOtp(user.Id);
                await _verificationRepository.SendOtpViaMail(user.Email, user.FirstName, newOtp.otp);

                _logger.LogInformation("OTP sent successfully to {Email}", user.Email);
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.IsSuccess = true;
                return Ok(_apiResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending OTP.");
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.IsSuccess = false;
                _apiResponse.ErrorMessages.Clear();
                _apiResponse.ErrorMessages.Add(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, _apiResponse);
            }
        }


        [HttpPost("verifyOtp")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> VerifyOtp([FromBody] VerificationCreateDTO verificationCreateDTO)
        {
            try
            {
                if (verificationCreateDTO.userId == null)
                {
                    string message = "Invalid data to verify the otp";
                    _logger.LogError(message);
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.ErrorMessages.Add(message);
                    return BadRequest(_apiResponse);
                }
                _logger.LogInformation("Checking user exists in db");
                ApplicationUser user = await _userRepository.GetAsync(u => u.Id == verificationCreateDTO.userId, tracked: false);
                if (user == null)
                {
                    string message = "User Not Found";
                    _logger.LogInformation(message);
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.ErrorMessages.Add(message);
                    return BadRequest(_apiResponse);
                }
                _logger.LogInformation("Retrieving otp details");
                Verification verification = await _verificationRepository.GetAsync(u => u.userId == user.Id);
                if(verification == null)
                {
                    string message = "Otp details not found";
                    _logger.LogInformation(message);
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.ErrorMessages.Add(message);
                    return BadRequest(_apiResponse);
                }
                else
                {
                    if (verification.ExpiresAt <= DateTime.Now)
                    {
                        //deleting exist otp in case expires
                        await _verificationRepository.DeleteAsync(verification);
                        string message = "Otp Expired request a new otp";
                        _logger.LogInformation(message);
                        _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                        _apiResponse.ErrorMessages.Add(message);
                        return BadRequest(_apiResponse);
                    }
                }
                bool result = await _verificationRepository.VerifyOtp(verificationCreateDTO.otp, verification.otp, verification.salt);
                if (!result)
                {
                    string message = "Please Enter Valid Otp";
                    _logger.LogInformation(message);
                    _apiResponse.StatusCode = HttpStatusCode.BadRequest;
                    _apiResponse.ErrorMessages.Add(message);
                    return BadRequest(_apiResponse);
                }

                //delete otp if user is valid
                await _verificationRepository.DeleteAsync(verification);
                user.IsVerified = true;
                ApplicationUser userUpdatedDetails = await _userRepository.UpdateUser(user);
                _logger.LogInformation("sending updated application user details to user");
                _apiResponse.StatusCode = HttpStatusCode.OK;
                _apiResponse.Result = new {
                    UserId=userUpdatedDetails.Id 
                };
                return Ok(_apiResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                _apiResponse.IsSuccess = false;
                _apiResponse.StatusCode = HttpStatusCode.InternalServerError;
                _apiResponse.ErrorMessages.Add(ex.Message);
                _apiResponse.IsSuccess = false;
                return StatusCode(StatusCodes.Status500InternalServerError, _apiResponse);

            }
        }
    }
}
