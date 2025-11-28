
   ///version: 1.0.2
namespace UserService.Models;

public class UserMessage
{
   public Guid Id { get; set; } = Guid.NewGuid();
   public Guid UserId { get; set; }
   public string? Title { get; set; }
   public string? Content { get; set; }
   public string? Icon { get; set; }
   public bool Seen { get; set; }
   public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}