namespace Rescuemap.consumer.Models;

public class InboxMessage
{
   public Guid Id { get; set; } = Guid.NewGuid();
   public Guid SenderId { get; set; }
   public Guid ReceiverId { get; set; }
   public string? Content { get; set; }
   public bool Seen { get; set; } = false;
   public DateTime? SeenAt { get; set; }
   public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}