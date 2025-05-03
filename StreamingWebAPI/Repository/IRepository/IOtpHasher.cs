namespace StreamingWebAPI.Repository.IRepository
{
    public interface IOtpHasher
    {
        string HashOtp(string otp, out string salt);
        bool VerifyOtp(string otp, string hashedOtp, string salt);
    }
}
