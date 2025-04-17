using StreamingAPI.Data;
using StreamingAPI.Models;

namespace StreamingAPI.Repository
{
    public class UserRepository : Repository<User>
    {
        public UserRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }
    }
}
