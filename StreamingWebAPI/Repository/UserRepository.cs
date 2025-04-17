using StreamingWebAPI.Data;
using StreamingWebAPI.Models;


namespace StreamingWebAPI.Repository
{
    public class UserRepository : Repository<User>
    {
        public UserRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }
    }
}
