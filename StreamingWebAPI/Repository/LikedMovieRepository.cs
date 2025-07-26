using Microsoft.EntityFrameworkCore;
using StreamingWebAPI.Data;
using StreamingWebAPI.Models;
using StreamingWebAPI.Repository.IRepository;

namespace StreamingWebAPI.Repository
{
    public class LikedMovieRepository : Repository<LikedMovie>, ILikedMovieRepository
    {
    
        private readonly ApplicationDbContext _context;

        public LikedMovieRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> ExistsAsync(string userId, int contentId)
        {
            return await _context.LikedMovies
                .AnyAsync(w => w.UserId == userId && w.ContentId == contentId);
        }

        public async Task<LikedMovie> GetByUserAndContentAsync(string userId, int contentId)
        {
            return await _context.LikedMovies
                .FirstOrDefaultAsync(w => w.UserId == userId && w.ContentId == contentId);
        }
    }
}
