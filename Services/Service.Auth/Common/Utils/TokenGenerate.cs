using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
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

   public static string GenerateJwtToken(User user, IConfiguration config)
   {
      var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["JwtSettings:Secret"]!));
      var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

      var claims = new List<Claim>
      {
         new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
         new Claim(JwtRegisteredClaimNames.GivenName, user.FirstName),
         new Claim(JwtRegisteredClaimNames.FamilyName, user.LastName),
         new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
      };
      claims.AddRange(user.Roles.Select(r => new Claim(ClaimTypes.Role, r)));

      var token = new JwtSecurityToken(
          issuer: config["JwtSettings:Issuer"],
          audience: config["JwtSettings:Audience"],
          claims: claims,
          expires: DateTime.Now.AddMinutes(Convert.ToInt32(config["JwtSettings:ExpiryMinutes"])),
          signingCredentials: credentials);

      return new JwtSecurityTokenHandler().WriteToken(token);
   }
   
   public static bool ValidateJwtToken(string token, IConfiguration config)
   {
      var tokenHandler = new JwtSecurityTokenHandler();
      var key = Encoding.UTF8.GetBytes(config["JwtSettings:Secret"]!);
      try
      {
         var validationParameters = new TokenValidationParameters
         {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = config["JwtSettings:Issuer"],
            ValidAudience = config["JwtSettings:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ClockSkew = TimeSpan.Zero 
         };

         var principal = tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);

         if (validatedToken is not JwtSecurityToken jwtToken ||
             !jwtToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
         {
            return false;
         }
         return true;
      }
      catch
      {
         return false;
      }
   }
}