using Microsoft.EntityFrameworkCore;
using UserService.Models;

namespace UserService.Context
{
   public class UserContext : DbContext
   {
      public UserContext(DbContextOptions<UserContext> options) : base(options) { }

      public DbSet<UserLocation> UserLocations { get; set; } = null!;
      public DbSet<NotificationGroup> NotificationGroups { get; set; }
      public DbSet<UserNotiGroup> UserNotiGroups { get; set; }
      public DbSet<UserMessage> UserMessages { get; set; }

      protected override void OnModelCreating(ModelBuilder modelBuilder)
      {
         base.OnModelCreating(modelBuilder);

         modelBuilder.Entity<UserLocation>(entity =>
         {
            entity.ToTable("UserLocations");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.MaQuan)
                     .IsRequired()
                     .HasMaxLength(50);

            entity.Property(e => e.TenQuan)
                     .IsRequired()
                     .HasMaxLength(100);

            entity.Property(e => e.CheckIn)
                     .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(e => e.CreatedAt)
                     .HasDefaultValueSql("CURRENT_TIMESTAMP");
         });
         modelBuilder.Entity<NotificationGroup>(entity =>
         {
            entity.ToTable("NotificationGroups"); // Tên bảng 
            entity.HasKey(e => e.Id);             // Khoá chính
            entity.Property(e => e.GroupCode).IsRequired().HasMaxLength(100);
            entity.Property(e => e.GroupName).HasMaxLength(255);
            entity.Property(e => e.Active).HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");
         });

         modelBuilder.Entity<UserNotiGroup>(entity =>
         {
            entity.ToTable("UserNotiGroups");

            entity.HasKey(x => x.Id);

            // FK đến NotificationGroup
            entity.HasOne(ug => ug.notificationGroup)
                  .WithMany(g => g.UserNotiGroups)
                  .HasForeignKey(ug => ug.GroupID)
                  .OnDelete(DeleteBehavior.Cascade);
         });

         modelBuilder.Entity<UserMessage>(entity =>
         {
            entity.ToTable("UserMessages");
            entity.HasKey(x => x.Id);
            entity.Property(e => e.Seen).HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");
         });
      }
   }
}
