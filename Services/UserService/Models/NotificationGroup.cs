
   ///version: 1.0.2
namespace UserService.Models;

public class NotificationGroup
{
   public Guid Id { get; set; } = Guid.NewGuid();
   public string GroupCode { get; set; } = null!;
   public string? GroupName { get; set; }
   public bool Active { get; set; }
   public string? Description { get; set; }
   public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
   public ICollection<UserNotiGroup> UserNotiGroups { get; set; } = new List<UserNotiGroup>();
}