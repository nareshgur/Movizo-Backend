using StreamingWebAPI.Data;
using StreamingWebAPI.Models;
using StreamingWebAPI.Repository.IRepository;

namespace StreamingWebAPI.Repository
{
    public class NotificationRepository : Repository<Notification>,INotificationRepository
    {
        public NotificationRepository(ApplicationDbContext applicationDb) : base(applicationDb)
        {
            
        }
    }
}
