using Microsoft.EntityFrameworkCore;
using StreamingWebAPI.Data;
using StreamingWebAPI.Models;
using StreamingWebAPI.Repository.IRepository;

namespace StreamingWebAPI.Repository
{
    public class WishlistRepository : Repository<Wishlist>, IWishlistRepository
    {
        private readonly ApplicationDbContext _context;

        public WishlistRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> ExistsAsync(string userId, int contentId)
        {
            return await _context.Wishlists
                .AnyAsync(w => w.UserId == userId && w.ContentId == contentId);
        }

        public async Task<Wishlist> GetByUserAndContentAsync(string userId, int contentId)
        {
            return await _context.Wishlists
                .FirstOrDefaultAsync(w => w.UserId == userId && w.ContentId == contentId);
        }
    }
}
