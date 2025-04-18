using StreamingWebAPI.Data;
using StreamingWebAPI.Models;

using StreamingWebAPI.Repository;
using StreamingWebAPI.Repository.IRepository;

namespace StreamingWebAPI.Repository
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        private readonly ApplicationDbContext _context;
        public UserRepository( ApplicationDbContext db) : base(db)
        {
            _context = db;
        }

        public async Task<User> UpdateUser(User obj)
        {
            var updatedObj = _context.Users.Update(obj);
            await _context.SaveChangesAsync();

            return updatedObj.Entity;
        }
    }
}
