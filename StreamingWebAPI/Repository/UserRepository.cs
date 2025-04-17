using StreamingWebAPI.Data;
using StreamingWebAPI.Models;
using StreamingWebAPI.Repository;

namespace StreamingWebAPI.Repository
{
    public class UserRepository : Repository<User>
    {
        public UserRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }
    }
}
