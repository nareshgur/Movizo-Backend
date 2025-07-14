using System.Text.Json.Serialization;

namespace StreamingWebAPI.Models.DTO.VerificationDTOS
{
    public class SendOtpRequest
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }
        [JsonPropertyName("email")]
        public string? Email { get; set; }
    }

}
