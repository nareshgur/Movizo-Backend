using StreamingWebAPI.Models;

namespace StreamingWebAPI.Repository.IRepository
{
    public interface IVerificationRepository:IRepository<Verification>
    {
        Task<Verification> GenerateOtp(string id);
        Task<bool> VerifyOtp(string otp, string hashedOtp, string salt);
        Task SendOtpViaMail(string email, string name, string otp);

        Task SendEmailFromSupportService(string email, string name, string subject, string message);

        
    }
}
