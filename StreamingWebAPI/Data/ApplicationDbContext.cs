using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StreamingWebAPI.Constants;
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
        //public DbSet<User> Users { get; set; }
        public DbSet<Content> Contents { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }

        public DbSet<Wishlist> Wishlists { get; set; }
        public DbSet<LikedMovie>LikedMovies { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Verification> Verifications { get; set; }
        public DbSet<SupportService> SupportServices { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
           
            //modelBuilder.Entity<Verification>(entity =>
            //{
            //    entity.Property(e => e.userId)
            //})

            modelBuilder.Entity<Plan>(entity =>
            {
                entity.Property(e => e.Name)
                      .HasConversion(
                          v => v.ToString(),                    // Convert enum to string
                          v => (PlanType)Enum.Parse(typeof(PlanType), v)); // Convert string back to enum
            });




            modelBuilder.Entity<Notification>(entity =>
            {
                entity.Property(e => e.Type)
                      .HasConversion(
                          v => v.ToString(),                    // Convert enum to string
                          v => (NotificationType)Enum.Parse(typeof(NotificationType), v)); // Convert string back to enum
            });


            modelBuilder.Entity<Subscription>(entity =>
            {
                entity.Property(e => e.Status)
                      .HasConversion(
                          v => v.ToString(),                    // Convert enum to string
                          v => (Status)Enum.Parse(typeof(Status), v)); // Convert string back to enum
            });

            //modelBuilder.Entity<Payment>()
            //    .HasOne(p => p.PaymentMethod)
            //    .WithMany()
            //    .HasForeignKey(p => p.PaymentMethodId)
            //    .OnDelete(DeleteBehavior.Restrict);  // <-- Important

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);


            //modelBuilder.Entity<ApplicationUser>().Property<string>("ApplicationUserId");
        }
    }
}
