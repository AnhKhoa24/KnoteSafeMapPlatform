
namespace Service.Auth.Models
{
   public class User
   {
      public Guid Id { get; set; } = Guid.NewGuid();
      public string FirstName { get; set; } = null!;
      public string LastName { get; set; } = null!;
      public string Username { get; set; } = null!;
      public string PasswordHash { get; set; } = null!;
      public string[] Roles { get; set; } = Array.Empty<string>();
      public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
      public List<RefreshToken> RefreshTokens { get; set; } = new();
   }
}
