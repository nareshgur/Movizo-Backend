using StreamingWebAPI.Constants;
using StreamingWebAPI.Repository.IRepository;
using System.Security.Cryptography;
using System.Text;

namespace StreamingWebAPI.Repository
{
    public class OtpHasher : IOtpHasher
    {
        public string HashOtp(string otp, out string salt)
        {
            //This generates 16 random bytes (128 bits) using a secure random number generator provided by the .NET cryptography library
            salt = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(otp + salt);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        public bool VerifyOtp(string otp, string hashedOtp, string salt)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(otp + salt);
            var hash = sha256.ComputeHash(bytes);
            var hashString = Convert.ToBase64String(hash);
            return hashString == hashedOtp;
        }
    }
}
