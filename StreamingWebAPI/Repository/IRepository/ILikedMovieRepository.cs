using StreamingWebAPI.Models;

namespace StreamingWebAPI.Repository.IRepository
{
    public interface ILikedMovieRepository : IRepository<LikedMovie>
    {
        Task<bool> ExistsAsync(string userId, int contentId);
        Task<LikedMovie> GetByUserAndContentAsync(string userId, int contentId);
    }
}
