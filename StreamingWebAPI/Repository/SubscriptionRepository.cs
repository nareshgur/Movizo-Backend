using Microsoft.EntityFrameworkCore;
using StreamingWebAPI.Constants;
using StreamingWebAPI.Data;
using StreamingWebAPI.Models;
using StreamingWebAPI.Repository.IRepository;

namespace StreamingWebAPI.Repository
{
    public class SubscriptionRepository : Repository<Subscription>, ISubscriptionRepository
    {
        private readonly ApplicationDbContext _context;
        public SubscriptionRepository(ApplicationDbContext db) : base(db)
        {
            _context = db;
        }

        public async Task<Subscription> UpdateSubscription(Subscription obj)
        {
            var updatedObj = _context.Subscriptions.Update(obj);
            await _context.SaveChangesAsync();

            return updatedObj.Entity;
        }
        public async Task<Subscription> GetLatestSubscriptionAsync(string userId)
        {
            return await _context.Subscriptions
                .Include(s => s.Plan)
                .Include(s => s.User)
                .Where(s => s.UserId == userId && s.Status == Status.Active && s.EndDate >= DateTime.UtcNow)
                .OrderByDescending(s => s.EndDate)
                .FirstOrDefaultAsync();
        }
    }
}
