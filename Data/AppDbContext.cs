using DatingBackend.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace DatingBackend.Data
{
    public class AppDbContext : IdentityDbContext<AppUser, IdentityRole<int>, int>
    {
        public DbSet<Users> Users { get; set; }
        public DbSet<Messages> Messages { get; set; }
        public DbSet<Match> Match { get; set; }
        public DbSet<UserLike> UsersLikes { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // This must be called first to configure Identity tables
            base.OnModelCreating(modelBuilder);

            // Configure the relationship between AppUser and Users
            modelBuilder.Entity<AppUser>()
                .HasOne(au => au.UserProfile)
                .WithOne()
                .HasForeignKey<AppUser>(au => au.UserProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure UserLike relationships
            modelBuilder.Entity<UserLike>()
                .HasOne(ul => ul.LikerUser)
                .WithMany(u => u.LikesGiven)
                .HasForeignKey(ul => ul.LikerUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserLike>()
                .HasOne(ul => ul.LikedUser)
                .WithMany(u => u.LikesReceived)
                .HasForeignKey(ul => ul.LikedUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure Match relationships  
            modelBuilder.Entity<Match>()
                .HasOne(m => m.User1)
                .WithMany(u => u.MatchesAsUser1)
                .HasForeignKey(m => m.User1Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Match>()
                .HasOne(m => m.User2)
                .WithMany(u => u.MatchesAsUser2)
                .HasForeignKey(m => m.User2Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Messages>()
                .HasOne(m => m.Receiver)
                .WithMany(u => u.ReceivedMessages)
                .HasForeignKey(m => m.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Messages>()
                .HasOne(m => m.Match)
                .WithMany(m => m.Messages)
                .HasForeignKey(m => m.MatchId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}