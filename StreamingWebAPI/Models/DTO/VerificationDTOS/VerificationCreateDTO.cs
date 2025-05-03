using StreamingWebAPI.Constants;

namespace StreamingWebAPI.Models.DTO.VerificationDTOS
{
    public class VerificationCreateDTO
    {
        public string userId { get; set; }
        public string otp { get; set; }
    }
}
