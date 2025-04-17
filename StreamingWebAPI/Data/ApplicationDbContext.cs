using Microsoft.EntityFrameworkCore;
using StreamingAppBackend.Models;

namespace StreamingAppBackend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }

        public DbSet<User> Users { get; set; }
        //public DbSet<Content> Contents { get; set; }
        //public DbSet<Plan> Plans { get; set; }
        //public DbSet<Subscription> Subscriptions { get; set; }

    }
}
