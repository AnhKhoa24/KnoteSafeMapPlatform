
   ///version: 1.0.2
   namespace UserService.Models
   {
      public class User
      {
         public Guid Id { get; set; } = Guid.NewGuid();
         public string FirstName { get; set; } = null!;
         public string LastName { get; set; } = null!;
         public string Username { get; set; } = null!;
         public string PasswordHash { get; set; } = null!;
         public List<string> Roles { get; set; } = new();
         public string? Email { get; set; }
         public string? Phone {get; set;}
         public string? Provider { get; set; } 
         public string? ProviderId { get; set; }
         public string? Picture { get; set; }
         public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
         public List<RefreshToken> RefreshTokens { get; set; } = new();
         public RecueUserOnMap? RecueUserOnMap { get; set; }
         public bool? IsTest {get; set;} = false;
      }
   }
