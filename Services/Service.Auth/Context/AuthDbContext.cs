using Microsoft.EntityFrameworkCore;
using Service.Auth.Models;

namespace Service.Auth.Context
{
   public class AuthDbContext : DbContext
   {
      public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options) { }

      public DbSet<User> Users { get; set; }
      public DbSet<RefreshToken> RefreshTokens { get; set; }

      protected override void OnModelCreating(ModelBuilder modelBuilder)
      {
         base.OnModelCreating(modelBuilder);

         modelBuilder.Entity<User>()
             .Property(u => u.Roles)
             .HasColumnType("text[]");

         modelBuilder.Entity<User>()
             .HasMany(u => u.RefreshTokens)
             .WithOne(r => r.User)
             .HasForeignKey(r => r.UserId)
             .OnDelete(DeleteBehavior.Cascade);
      }
   }
}
