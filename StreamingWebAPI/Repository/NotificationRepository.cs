using MailKit.Net.Smtp;
using MimeKit;
using StreamingWebAPI.Constants;
using StreamingWebAPI.Data;
using StreamingWebAPI.Models;
using StreamingWebAPI.Repository.IRepository;
using static System.Net.WebRequestMethods;

namespace StreamingWebAPI.Repository
{
    public class NotificationRepository : Repository<Notification>,INotificationRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IOtpHasher _otpHasher;
        private readonly MimeMessage _message;
        private readonly ISmtpClient _smtpClient;

        public NotificationRepository(ApplicationDbContext applicationDbContext, IOtpHasher otpHasher, ISmtpClient smtpClient) : base(applicationDbContext)
        {
            _context = applicationDbContext;
            _otpHasher = otpHasher;
            _smtpClient = smtpClient;
            _message = new MimeMessage();
        }

        public async Task SendNotification(string email, string name, string subject, string message)
        {
            _message.From.Add(new MailboxAddress(AppConstants.AppName, AppConstants.Email));
            _message.To.Add(new MailboxAddress(name, email));
            _message.Subject = subject;
            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = $@"
    <div style=""font-family: 'Segoe UI', sans-serif; background-color: #f9f9f9; padding: 20px; max-width: 700px; margin: auto; border-radius: 8px;"">
    <div style=""background-color: #ffffff; padding: 30px; border-radius: 8px; box-shadow: 0 2px 8px rgba(0,0,0,0.05);"">
        
        <div style=""text-align: center;"">
            <img src=""{AppConstants.AppLogo}"" alt=""{AppConstants.AppName} Logo"" style=""width: 100px; margin-bottom: 10px;"" />
            <h2 style=""color: #e50914; margin-bottom: 5px;"">🎬 New Movie Release Alert!</h2>
            <p style=""color: #666;"">{DateTime.UtcNow.ToString("MMMM dd, yyyy")}</p>
        </div>

        <hr style=""margin: 20px 0; border: none; border-top: 1px solid #eee;"" />

        <p style=""font-size: 16px; color: #333;"">Hi <strong style=""color: #e50914;"">{name}</strong>,</p>

        <p style=""font-size: 15px; color: #444;"">
            We are thrilled to announce a brand new blockbuster is now available on <strong>{AppConstants.AppName}</strong>! Get ready for an unforgettable cinematic experience.
        </p>

        <div style=""margin: 20px 0;"">
            <img src=""https://your-movie-poster-link.com"" alt=""Movie Poster"" style=""width: 100%; max-height: 300px; object-fit: cover; border-radius: 5px;"" />
        </div>

        <p style=""font-size: 15px; color: #444;"">
            Watch trailers, explore cast details, and start streaming now!
        </p>

        <div style=""margin-top: 30px; text-align: center;"">
            <a href=""https://your-app-url.com"" style=""display: inline-block; padding: 12px 24px; background-color: #e50914; color: #fff; text-decoration: none; border-radius: 5px; font-size: 15px;"">
                ▶️ Watch Now on {AppConstants.AppName}
            </a>
        </div>

        <hr style=""margin: 30px 0; border: none; border-top: 1px solid #eee;"" />

        <p style=""font-size: 13px; color: #999; text-align: center;"">
            This is an automated message from {AppConstants.AppName}. Please do not reply.<br />
            &copy; {DateTime.UtcNow.Year} {AppConstants.AppName}. All rights reserved.
        </p>
    </div>
</div>
"
            };

            _message.Body = bodyBuilder.ToMessageBody();
            await _smtpClient.ConnectAsync("smtp.gmail.com", 465, true);
            await _smtpClient.AuthenticateAsync(AppConstants.ContactEmail, AppConstants.ContactEmailPassword);
            await _smtpClient.SendAsync(_message);
            await _smtpClient.DisconnectAsync(true);

        }
    }
}
