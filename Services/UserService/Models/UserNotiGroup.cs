
   ///version: 1.0.2
namespace UserService.Models;

public class UserNotiGroup
{
   public Guid Id { get; set; } = Guid.NewGuid();
   public Guid GroupID { get; set; }
   public Guid UserId { get; set; }
   public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
   public NotificationGroup? notificationGroup { get; set; }
}