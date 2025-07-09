using StreamingWebAPI.Models;

namespace StreamingWebAPI.Repository.IRepository
{
    public interface ISubscriptionRepository : IRepository<Subscription>
    {
        Task<Subscription> GetLatestSubscriptionAsync(string userId);

        Task<Subscription> UpdateSubscription(Subscription obj);
    }
}
