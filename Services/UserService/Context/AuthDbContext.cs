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
      public DbSet<RecueUserOnMap> RecueUserOnMaps { get; set; }

      public DbSet<User> Users { get; set; }
      public DbSet<RefreshToken> RefreshTokens { get; set; }
      public DbSet<Rescue> Rescues { get; set; }

      public DbSet<InboxMessage> InboxMessages { get; set; }

      public DbSet<UserConnection> UserConnections { get; set; }

      protected override void OnModelCreating(ModelBuilder modelBuilder)
      {
         base.OnModelCreating(modelBuilder);
         
         modelBuilder.Entity<UserConnection>(entity =>
         {
            entity.ToTable("UserConnections");
            entity.HasKey(x => x.Id);
         });

         modelBuilder.Entity<InboxMessage>(entity =>
         {
            entity.ToTable("InboxMessages");
            entity.HasKey(r => r.Id);
            entity.Property(r => r.CreatedAt)
                  .HasDefaultValueSql("NOW()");
         });

         modelBuilder.Entity<Rescue>(entity =>
         {
            entity.ToTable("Rescues");
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Status)
                  .HasConversion<string>()
                  .HasMaxLength(50);

            entity.Property(r => r.CreatedAt)
                  .HasDefaultValueSql("NOW()");

            entity.Property(r => r.UpdatedAt)
                  .IsRequired(false);

            entity.Property(r => r.Route).HasColumnType("text");
         });

         modelBuilder.Entity<User>()
             .Property(u => u.Roles)
             .HasColumnType("text[]");

         modelBuilder.Entity<User>()
             .HasMany(u => u.RefreshTokens)
             .WithOne(r => r.User)
             .HasForeignKey(r => r.UserId)
             .OnDelete(DeleteBehavior.Cascade);

         modelBuilder.Entity<User>()
            .HasOne(u => u.RecueUserOnMap)
            .WithOne(r => r.User)
            .HasForeignKey<RecueUserOnMap>(r => r.UserId);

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

         modelBuilder.Entity<RecueUserOnMap>(entity =>
         {
            entity.ToTable("RecueUserOnMaps");
            entity.HasKey(x => x.Id);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");
         });
      }
   }
}
