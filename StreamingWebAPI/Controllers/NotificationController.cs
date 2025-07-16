using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StreamingWebAPI.Models.DTO.NotificationDTOS;
using StreamingWebAPI.Models;
using StreamingWebAPI.Repository.IRepository;
using System.Net;
using Microsoft.AspNetCore.Identity;

namespace StreamingWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<NotificationController> _logger;
        private readonly IVerificationRepository _verificationRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        public NotificationController(INotificationRepository notificationRepository, IMapper mapper, ILogger<NotificationController> logger,UserManager<ApplicationUser> userManager,IVerificationRepository verficationRepository)
        {
            _notificationRepository = notificationRepository;
            _mapper = mapper;
            _logger = logger;
            _userManager = userManager;
            _verificationRepository = verficationRepository;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllNotifications(int pageNumber = 1, int pageSize = 10)
        {
            ApiResponse response = new ApiResponse();
            try
            {
                var notifications = await _notificationRepository.GetAllAsync(null, pageNumber, pageSize, "User,Content");
                var notificationDTOs = _mapper.Map<List<NotificationDTO>>(notifications);
                response.Result = notificationDTOs;
                response.StatusCode = HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAllNotifications");
                response.IsSuccess = false;
                response.ErrorMessages.Add(ex.Message);
                response.StatusCode = HttpStatusCode.InternalServerError;
            }
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpGet("user/{userId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUserNotifications(string userId)
        {
            ApiResponse response = new ApiResponse();
            try
            {
                var notifications = await _notificationRepository.GetAllAsync(n => n.UserId == userId, includedProperties: "Content");
                var notificationDTOs = _mapper.Map<List<NotificationDTO>>(notifications);
                response.Result = notificationDTOs;
                response.StatusCode = HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetUserNotifications");
                response.IsSuccess = false;
                response.ErrorMessages.Add(ex.Message);
                response.StatusCode = HttpStatusCode.InternalServerError;
            }
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetNotification(int id)
        {
            ApiResponse response = new ApiResponse();
            try
            {
                var notification = await _notificationRepository.GetAsync(n => n.Id == id, includedProperties: "Content,User");
                if (notification == null)
                {
                    response.StatusCode = HttpStatusCode.NotFound;
                    response.IsSuccess = false;
                    response.ErrorMessages.Add("Notification not found");
                    return NotFound(response);
                }
                response.Result = _mapper.Map<NotificationDTO>(notification);
                response.StatusCode = HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetNotification");
                response.IsSuccess = false;
                response.ErrorMessages.Add(ex.Message);
                response.StatusCode = HttpStatusCode.InternalServerError;
            }
            return StatusCode((int)response.StatusCode, response);
        }

        //[HttpPost]
        //[ProducesResponseType(StatusCodes.Status201Created)]
        //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //public async Task<IActionResult> CreateNotification([FromBody] NotificationCreateDTO createDto)
        //{
        //    ApiResponse response = new ApiResponse();
        //    try
        //    {
        //        var notification = _mapper.Map<Notification>(createDto);
        //        notification.CreatedAt = DateTime.UtcNow;

        //        var created = await _notificationRepository.CreateAsync(notification);
        //        var dto = _mapper.Map<NotificationDTO>(created);

        //        response.Result = dto;
        //        response.StatusCode = HttpStatusCode.Created;
        //        return CreatedAtAction(nameof(GetNotification), new { id = created.Id }, response);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error in CreateNotification");
        //        response.IsSuccess = false;
        //        response.ErrorMessages.Add(ex.Message);
        //        response.StatusCode = HttpStatusCode.InternalServerError;
        //    }
        //    return StatusCode((int)response.StatusCode, response);
        //}


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CreateNotification([FromBody] NotificationCreateDTO createDto)
        {
            ApiResponse response = new ApiResponse();
            try
            {
                if (createDto == null)
                {
                    response.StatusCode = HttpStatusCode.BadRequest;    
                    response.IsSuccess = false;
                    response.ErrorMessages.Add("Notification cant be null");
                    return BadRequest(response);
                }



                var notification = _mapper.Map<Notification>(createDto);
                //Console.WriteLine(notification.User.Id);

                var user = await _userManager.FindByIdAsync(notification.UserId);

                if (user == null)
                {
                    _logger.LogWarning("User not found with ID: {UserId}", notification.UserId);
                    response.StatusCode = HttpStatusCode.NotFound;
                    response.IsSuccess = false;
                    response.ErrorMessages.Add("User not found.");
                    return NotFound(response);
                }

                if (string.IsNullOrEmpty(user.Email))
                {
                    _logger.LogWarning("User email is null for ID: {UserId}", user.Id);
                    response.StatusCode = HttpStatusCode.BadRequest;
                    response.IsSuccess = false;
                    response.ErrorMessages.Add("User email is not available.");
                    return BadRequest(response);
                }

                string message = "";
                var userName = "";
                if(user != null)
                {
                    notification.User = user;
                    userName = user.FirstName;
                    
                }

                if (!user.IsVerified)
                {
                    message = "User is not verified/valid";
                    _logger.LogWarning(message);
                    response.StatusCode = HttpStatusCode.BadRequest;
                    response.IsSuccess = false;
                    response.ErrorMessages.Add(message);
                    return BadRequest(response);
                }

                

                notification.CreatedAt = DateTime.UtcNow;

                var created = await _notificationRepository.CreateAsync(notification);
                var dto = _mapper.Map<NotificationDTO>(created);


                message = "hurray ! New Movie is released available only on Movizo ";
                await _verificationRepository.SendEmailFromSupportService(dto.Email, userName, "Movizo", message);
                response.Result = dto;
                response.StatusCode = HttpStatusCode.Created;
                return CreatedAtAction(nameof(GetNotification), new { id = created.Id }, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateNotification");
                response.IsSuccess = false;
                response.ErrorMessages.Add(ex.Message);
                response.StatusCode = HttpStatusCode.InternalServerError;
            }
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpPut("markread/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            ApiResponse response = new ApiResponse();
            try
            {
                var notification = await _notificationRepository.GetAsync(n => n.Id == id);
                if (notification == null)
                {
                    response.StatusCode = HttpStatusCode.NotFound;
                    response.IsSuccess = false;
                    response.ErrorMessages.Add("Notification not found");
                    return NotFound(response);
                }
                notification.IsRead = true;
                await _notificationRepository.SaveChanges();
                response.StatusCode = HttpStatusCode.NoContent;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in MarkAsRead");
                response.IsSuccess = false;
                response.ErrorMessages.Add(ex.Message);
                response.StatusCode = HttpStatusCode.InternalServerError;
            }
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteNotification(int id)
        {
            ApiResponse response = new ApiResponse();
            try
            {
                var notification = await _notificationRepository.GetAsync(n => n.Id == id);
                if (notification == null)
                {
                    response.StatusCode = HttpStatusCode.NotFound;
                    response.IsSuccess = false;
                    response.ErrorMessages.Add("Notification not found");
                    return NotFound(response);
                }
                await _notificationRepository.DeleteAsync(notification);
                response.StatusCode = HttpStatusCode.NoContent;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in DeleteNotification");
                response.IsSuccess = false;
                response.ErrorMessages.Add(ex.Message);
                response.StatusCode = HttpStatusCode.InternalServerError;
            }
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpGet("user/{userId}/unread")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUnreadNotifications(string userId)
        {
            ApiResponse response = new ApiResponse();
            try
            {
                var unreadNotifications = await _notificationRepository.GetAllAsync(n => n.UserId == userId && !n.IsRead, includedProperties: "Content");
                response.Result = _mapper.Map<List<NotificationDTO>>(unreadNotifications);
                response.StatusCode = HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetUnreadNotifications");
                response.IsSuccess = false;
                response.ErrorMessages.Add(ex.Message);
                response.StatusCode = HttpStatusCode.InternalServerError;
            }
            return StatusCode((int)response.StatusCode, response);
        }


    }
}
