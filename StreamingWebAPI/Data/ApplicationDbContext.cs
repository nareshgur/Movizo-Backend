using Microsoft.EntityFrameworkCore;
using StreamingWebAPI.Helpers;
using StreamingWebAPI.Models;

namespace StreamingWebAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Content> Contents { get; set; }
        //public DbSet<Plan> Plans { get; set; }
        //public DbSet<Subscription> Subscriptions { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(e => e.Role)
                      .HasConversion(
                          v => v.ToString(),                    // Convert enum to string
                          v => (RolesDTO)Enum.Parse(typeof(RolesDTO), v)); // Convert string back to enum
            });
        }
    }
}
