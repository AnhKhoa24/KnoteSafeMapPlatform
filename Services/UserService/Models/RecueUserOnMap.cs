
///version: 1.0.2
namespace UserService.Models;

public class RecueUserOnMap
{
   public Guid Id { get; set; } = Guid.NewGuid();
   public Guid UserId { get; set; }
   public double Latitude { get; set; }
   public double Longitude { get; set; }
   public bool IsOnline { get; set; }
   public string? TypeUser { get; set; }
   public bool? OnStatus { get; set; } = false;
   public string? ConnectionId { get; set; }
   public DateTime? OnlineAt { get; set; }
   public DateTime? OfflineAt { get; set; }
   public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
   public User User { get; set; } = null!;
}

public enum TypeUser
{
   victim,
   rescuer,
   rescuer_level1,
   rescuer_level2,
   unknown
}