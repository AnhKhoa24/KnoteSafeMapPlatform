using Microsoft.EntityFrameworkCore;
using Rescuemap.consumer.Models;

namespace Rescuemap.consumer.Context;

public class RescueContext : DbContext
{
   public RescueContext(DbContextOptions<RescueContext> options) : base(options) { }
   public DbSet<RecueUserOnMap> RecueUserOnMaps {get; set;}
   public DbSet<User> Users { get; set; }
   public DbSet<Rescue> Rescues { get; set; }
   public DbSet<InboxMessage> InboxMessages { get; set; }
}