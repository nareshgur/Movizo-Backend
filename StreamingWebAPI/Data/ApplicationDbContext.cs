using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StreamingWebAPI.Helpers;
using StreamingWebAPI.Models;

namespace StreamingWebAPI.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Content> Contents { get; set; }
        public DbSet<Plan> Plans { get; set; }
        //public DbSet<Subscription> Subscriptions { get; set; }

        //Notifications
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(e => e.Role)
                      .HasConversion(
                          v => v.ToString(),                    // Convert enum to string
                          v => (RolesDTO)Enum.Parse(typeof(RolesDTO), v)); // Convert string back to enum
            });

            modelBuilder.Entity<Plan>(entity =>
            {
                entity.Property(e => e.Name)
                      .HasConversion(
                          v => v.ToString(),                    // Convert enum to string
                          v => (PlanType)Enum.Parse(typeof(PlanType), v)); // Convert string back to enum
            });


            //modelBuilder.Entity<Notification>(entity =>
            //{
            //    entity.Property(e => e.Type)
            //          .HasConversion(
            //              v => v.ToString(),                    // Convert enum to string
            //              v => (NotificationType)Enum.Parse(typeof(NotificationType), v)); // Convert string back to enum
            //});
        }


    }
}
