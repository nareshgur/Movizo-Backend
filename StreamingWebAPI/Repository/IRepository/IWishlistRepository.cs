using StreamingWebAPI.Models;

namespace StreamingWebAPI.Repository.IRepository
{
    public interface IWishlistRepository : IRepository<Wishlist>
    {
        Task<bool> ExistsAsync(string userId, int contentId);
        Task<Wishlist> GetByUserAndContentAsync(string userId, int contentId);
    }
}
