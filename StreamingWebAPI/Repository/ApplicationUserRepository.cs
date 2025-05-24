using Microsoft.AspNetCore.Identity;
using StreamingWebAPI.Data;
using StreamingWebAPI.Models;
using StreamingWebAPI.Repository.IRepository;

namespace StreamingWebAPI.Repository
{
    public class ApplicationUserRepository : Repository<ApplicationUser>, IApplicationUserRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher<ApplicationUser> _passwordHasher;
        public ApplicationUserRepository(ApplicationDbContext applicationDbContext, IPasswordHasher<ApplicationUser> passwordHasher) : base(applicationDbContext)
        {
            _context = applicationDbContext;
            _passwordHasher = passwordHasher;
        }

        public async Task<ApplicationUser> UpdateUser(ApplicationUser obj)
        {
            var result = _context.ApplicationUsers.Update(obj);
            await _context.SaveChangesAsync();
            return result.Entity;
        }
        public async Task<ApplicationUser> UpdatePassword(ApplicationUser obj, string password)
        {
            obj.PasswordHash = _passwordHasher.HashPassword(obj, password);
            var result = _context.ApplicationUsers.Update(obj);
            await _context.SaveChangesAsync();
            return result.Entity;            
        }
    }
}
