using StreamingWebAPI.Data;
using StreamingWebAPI.Models;
using StreamingWebAPI.Repository.IRepository;

namespace StreamingWebAPI.Repository
{
    public class ApplicationUserRepository : Repository<ApplicationUser>, IApplicationUserRepository
    {
        private readonly ApplicationDbContext _context;
        public ApplicationUserRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
            _context = applicationDbContext;
        }

        public async Task<ApplicationUser> UpdateUser(ApplicationUser obj)
        {
            var result = _context.ApplicationUsers.Update(obj);
            await _context.SaveChangesAsync();
            return result.Entity;
        }
    }
}
