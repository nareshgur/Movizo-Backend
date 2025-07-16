using StreamingWebAPI.Models;

namespace StreamingWebAPI.Repository.IRepository
{
    public interface INotificationRepository : IRepository<Notification>
    {
        Task SendNotification(string email, string name, string subject, string message);
    }
}
