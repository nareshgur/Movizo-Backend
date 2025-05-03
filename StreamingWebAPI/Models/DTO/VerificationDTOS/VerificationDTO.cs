using StreamingWebAPI.Constants;

namespace StreamingWebAPI.Models.DTO.VerificationDTOS
{
    public class VerificationDTO
    {
        public int Id { get; set; }
        public string userId { get; set; }
        public string otp { get; set; }
    }
}
