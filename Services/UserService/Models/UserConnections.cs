namespace UserService.Models;


public class UserConnection
{
   public Guid Id { get; set; } = Guid.NewGuid();

   public Guid UserId { get; set; }

   public string ConnectionId { get; set; } = null!;
   public string? Type { get; set; }
   public long? duration { get; set; }

   public DateTime ConnectedAt { get; set; } = DateTime.UtcNow;

   public DateTime? DisconnectedAt { get; set; }

   public bool IsActive { get; set; } = true;

   public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}


public enum TypeConnection
{
   Notification,
   rescuemap
}