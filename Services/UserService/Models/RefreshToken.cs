
   ///version: 1.0.2
namespace UserService.Models;

public class RefreshToken
{
   public Guid Id { get; set; } = Guid.NewGuid();
   public string Token { get; set; } = string.Empty;
   public DateTime Expires { get; set; }
   public bool IsExpired => DateTime.UtcNow >= Expires;
   public DateTime Created { get; set; }
   public string CreatedByIp { get; set; } = string.Empty;
   public DateTime? Revoked { get; set; }
   public string? RevokedByIp { get; set; }
   public bool IsActive => Revoked == null && !IsExpired;
   public Guid UserId { get; set; }  
   public User? User { get; set; }
}
