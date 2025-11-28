
   ///version: 1.0.2
namespace UserService.Models;

public class UserLocation
{
   public Guid Id { get; set; } = Guid.NewGuid();
   public string MaQuan { get; set; } = null!;
   public string TenQuan { get; set; } = null!;
   public double Latitude { get; set; }
   public double Longitude { get; set;}
   public Guid UserId { get; set; }
   public DateTime CheckIn { get; set; } = DateTime.UtcNow;
   public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}