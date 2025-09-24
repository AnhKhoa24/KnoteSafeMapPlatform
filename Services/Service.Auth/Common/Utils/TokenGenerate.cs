using System.Security.Cryptography;
using Service.Auth.Models;

namespace Service.Auth.Common.Utils;


public static class TokenGenerate
{
   
   public static RefreshToken GenerateRefreshToken(string ipAddress)
   {
      var randomBytes = RandomNumberGenerator.GetBytes(64);
      return new RefreshToken
      {
         Token = Convert.ToBase64String(randomBytes),
         Expires = DateTime.UtcNow.AddDays(7),
         Created = DateTime.UtcNow,
         CreatedByIp = ipAddress
      };
   }
}