using StreamingWebAPI.Constants;
using System.ComponentModel.DataAnnotations;
namespace StreamingWebAPI.Models
{
    public class Verification
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string userId { get; set; }

        public ApplicationUser User { get; set; }
        public string otp { get; set; }
        public string salt { get; set; }
        public DateTime CreatedAt { get; set; }=DateTime.Now;
        public DateTime ExpiresAt { get; set; } = DateTime.Now.AddMinutes(AppConstants.OtpExpireTime);
    }
}
