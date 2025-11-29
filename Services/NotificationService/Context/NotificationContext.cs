using Microsoft.EntityFrameworkCore;
using NotificationService.Models;

namespace NotificationService.Context
{
   public class NotificationContext : DbContext
   {
      public NotificationContext(DbContextOptions<NotificationContext> options) : base(options) { }

      public DbSet<NotificationGroup> NotificationGroups { get; set; }
      public DbSet<UserNotiGroup> UserNotiGroups { get; set; }
      public DbSet<UserMessage> UserMessages { get; set; }
      public DbSet<UserConnection> UserConnections { get; set; }
      public DbSet<RecueUserOnMap> RecueUserOnMaps { get; set; }

      protected override void OnModelCreating(ModelBuilder modelBuilder)
      {
         base.OnModelCreating(modelBuilder);

         modelBuilder.Entity<RecueUserOnMap>(entity =>
         {
            entity.ToTable("RecueUserOnMaps");
            entity.HasKey(x => x.Id);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");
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


         modelBuilder.Entity<UserConnection>(entity =>
         {
            entity.ToTable("UserConnections");
            entity.HasKey(x => x.Id);
         });
      }
   }
}
