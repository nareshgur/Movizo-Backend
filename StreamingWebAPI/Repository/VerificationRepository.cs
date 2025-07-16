using MailKit.Net.Smtp;
using MimeKit;
using StreamingWebAPI.Constants;
using StreamingWebAPI.Data;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.VerificationDTOS;
using StreamingWebAPI.Repository.IRepository;
using static System.Net.WebRequestMethods;


namespace StreamingWebAPI.Repository
{
    public class VerificationRepository : Repository<Verification>, IVerificationRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IOtpHasher _otpHasher;
        private readonly MimeMessage _message;
        private readonly ISmtpClient _smtpClient;
        public VerificationRepository(ApplicationDbContext applicationDbContext, IOtpHasher otpHasher,  ISmtpClient smtpClient) : base(applicationDbContext)
        {
            _context = applicationDbContext;
            _otpHasher = otpHasher;
            _smtpClient = smtpClient;
            _message = new MimeMessage();
        }

        public async Task<Verification> GenerateOtp(string id)
        {
            string number = "";
            for (int i = 0; i < 6; i++) {
                number += new Random().Next(0, 9);
            }
            string salt;
            var hashedOtp = _otpHasher.HashOtp(number, out salt);
            Verification verification = new Verification
            {
                userId = id,
                otp = hashedOtp,
                salt = salt
            };
            var result = await _context.Verifications.AddAsync(verification);
            await _context.SaveChangesAsync();
            Verification createdVerification = new()
            {
                userId = id,
                Id = result.Entity.Id,
                otp = number,
            };
            return createdVerification;
        }

        public async Task SendOtpViaMail(string email, string name, string otp)
        {
            _message.From.Add(new MailboxAddress(AppConstants.AppName, AppConstants.Email));
            _message.To.Add(new MailboxAddress(name,email));
            _message.Subject = "Your OTP Code";
            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = $@"
                <div style=""font-family: 'Helvetica', Arial, sans-serif; min-width: 320px; max-width: 700px; margin: 0 auto; overflow: hidden; background-color: #f9f9f9; border-radius: 8px; padding: 20px; box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);"">
                  <div style=""text-align: center; border-bottom: 2px solid #00466a; padding-bottom: 15px;"">
                    <img src={AppConstants.AppLogo} hospital-logo"" alt={AppConstants.AppName} Logo"" style=""width: 120px; margin-bottom: 10px;"" />
                    <h1 style=""font-size: 1.6em; color: #00466a; margin: 0; font-weight: bold;"">{AppConstants.AppName}</h1>
                  </div>

                  <div style=""padding: 20px; background-color: #ffffff; border-radius: 6px; margin-top: 20px;"">
                    <p style=""font-size: 1.2em; color: #333; margin: 0 0 10px;"">Hi, <span style=""font-weight: bold; color: #00466a;"">{name}</span></p>
                    <p style=""font-size: 1.1em; color: #555; line-height: 1.6; margin: 0 0 15px;"">
                      Use the following OTP to complete your Sign-Up procedures. The OTP is valid for 5 minutes.
                    </p>
                    <h2 style=""background: #00466a; margin: 0 auto; width: max-content; padding: 10px 20px; color: #fff; border-radius: 4px; font-size: 1.4em;"">{otp}</h2>
                    <p style=""font-size: 1em; color: #777; margin: 20px 0 0;"">Best regards,</p>
                    <p style=""font-size: 1em; color: #00466a; font-weight: bold; margin: 0;"">{AppConstants.AppName} Team</p>
                  </div>

                  <footer style=""margin-top: 30px; text-align: center; font-size: 0.9em; color: #aaa; line-height: 1.4;"">
                    <p style=""margin: 0;"">&copy; 2024 {AppConstants.AppName}. All rights reserved.</p>
                  </footer>
                </div>"
            };
            _message.Body = bodyBuilder.ToMessageBody();
            await _smtpClient.ConnectAsync("smtp.gmail.com", 465,true);
            await _smtpClient.AuthenticateAsync(AppConstants.ContactEmail, AppConstants.ContactEmailPassword);
            await _smtpClient.SendAsync(_message);
            await _smtpClient.DisconnectAsync(true);
        }

        public async Task<bool> VerifyOtp(string otp, string hashedOtp, string salt)
        {
            bool result = _otpHasher.VerifyOtp(otp, hashedOtp, salt);
            return result;
        }

        public async Task SendEmailFromSupportService(string email, string name, string subject, string message)
        {
         
            _message.From.Add(new MailboxAddress(AppConstants.AppName, AppConstants.Email));
            _message.To.Add(new MailboxAddress(name, email));
            _message.Subject = subject;
            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = $@"
    <div style=""font-family: 'Segoe UI', sans-serif; background-color: #f4f4f4; padding: 20px; max-width: 700px; margin: auto; border-radius: 8px;"">
        <div style=""background-color: #ffffff; padding: 30px; border-radius: 8px; box-shadow: 0 2px 8px rgba(0,0,0,0.05);"">
            
            <div style=""text-align: center;"">
                <img src=""{AppConstants.AppLogo}"" alt=""{AppConstants.AppName} Logo"" style=""width: 100px; margin-bottom: 10px;"" />
                <h2 style=""color: #333; margin-bottom: 5px;"">{AppConstants.AppName} Notification</h2>
                <p style=""color: #888;"">{DateTime.UtcNow.ToString("MMMM dd, yyyy")}</p>
                  </div>

            <hr style=""margin: 20px 0; border: none; border-top: 1px solid #eee;"" />
                   
            <p style=""font-size: 16px; color: #333;"">Hi <strong style=""color: #00466a;"">{name}</strong>,</p>

            <p style=""font-size: 15px; color: #444;"">{message}</p>

            <div style=""margin-top: 30px;"">
                <a href="" style=""display: inline-block; padding: 12px 20px; background-color: #00466a; color: #fff; text-decoration: none; border-radius: 5px; font-size: 15px;"">
                    Visit {AppConstants.AppName}
                </a>
                  </div>
ss
            <hr style=""margin: 30px 0; border: none; border-top: 1px solid #eee;"" />

            <p style=""font-size: 13px; color: #999; text-align: center;"">
                This is a system-generated notification. Please do not reply.<br />
                &copy; {DateTime.UtcNow.Year} {AppConstants.AppName}. All rights reserved.
            </p>
        </div>
                </div>"
            };


            _message.Body = bodyBuilder.ToMessageBody();
            await _smtpClient.ConnectAsync("smtp.gmail.com", 465, true);
            await _smtpClient.AuthenticateAsync(AppConstants.ContactEmail, AppConstants.ContactEmailPassword);
            await _smtpClient.SendAsync(_message);
            await _smtpClient.DisconnectAsync(true);


        }
    }
}
