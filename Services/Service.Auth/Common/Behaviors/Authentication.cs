using FluentResults;
using Microsoft.EntityFrameworkCore;
using Service.Auth.Common.Errors;
using Service.Auth.Common.Interface;
using Service.Auth.Context;
using Service.Auth.Contracts;
using Service.Auth.Models;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Service.Auth.Common.Utils;

namespace Service.Auth.Common.Behaviors;

public class Authentication : IAuthentication
{
   private readonly AuthDbContext _context;
   private readonly IConfiguration _config;

   public Authentication(AuthDbContext context, IConfiguration config)
   {
      _context = context;
      _config = config;
   }

   public async Task<Result<AuthenticationResult>> Login(LoginRequest request)
   {
      var user = await _context.Users
    .Include(u => u.RefreshTokens)
    .FirstOrDefaultAsync(f => f.Username == request.Username);

      if (user is null)
      {
         return Result.Fail<AuthenticationResult>(new[] { new InvalidUser() });
      }

      bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
      if (!isPasswordValid)
      {
         return Result.Fail<AuthenticationResult>(new[] { new InvalidUser() });
      }

      string accessToken = GenerateJwtToken(user);
      var newRefreshToken = TokenGenerate.GenerateRefreshToken(request.IpAddress);
      newRefreshToken.UserId = user.Id;
      newRefreshToken.User = user;

      var oldActiveToken = user.RefreshTokens.FirstOrDefault(t => t.IsActive);
      if (oldActiveToken != null)
      {
         oldActiveToken.Revoked = DateTime.UtcNow;
         oldActiveToken.RevokedByIp = request.IpAddress;
      }
      await _context.RefreshTokens.AddAsync(newRefreshToken);
      await _context.SaveChangesAsync();


      return new AuthenticationResult(
          user.Id.ToString(),
          user.Username,
          user.FirstName,
          user.LastName,
          accessToken,
          newRefreshToken.Token
      );
   }


   public async Task<Result<AuthenticationResult>> RefreshToken(string refreshToken)
   {
      var validateToken = await _context.RefreshTokens.FirstOrDefaultAsync(x => x.IsExpired == true);
      if (validateToken is null)
      {
         return Result.Fail<AuthenticationResult>(new[] { new DuplicationEmailError() });
      }
      Result.Fail<AuthenticationResult>(new[] { new DuplicationEmailError() });

      throw new NotImplementedException();
   }

   public async Task<Result<AuthenticationResult>> Register(RegisterRequest authenticationRequest)
   {
      if (await _context.Users.FirstOrDefaultAsync(f => f.Username == authenticationRequest.Email) is not null)
      {
         return Result.Fail<AuthenticationResult>(new[] { new DuplicationEmailError() });
      }

      var user = new User
      {
         FirstName = authenticationRequest.FirstName,
         LastName = authenticationRequest.LastName,
         Username = authenticationRequest.Email,
         PasswordHash = BCrypt.Net.BCrypt.HashPassword(authenticationRequest.Password),
         Roles = Role.User.Roles.ToList()
      };

      string accessToken = GenerateJwtToken(user);
      var refreshToken = TokenGenerate.GenerateRefreshToken(authenticationRequest.IpAddress);

      user.RefreshTokens.Add(refreshToken);
      _context.Users.Add(user);
      await _context.SaveChangesAsync();

      return new AuthenticationResult
        (user.Id.ToString(),
         user.Username,
         user.FirstName,
         user.LastName,
         accessToken,
         refreshToken.Token);
   }

   private string GenerateJwtToken(User user)
   {
      var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JwtSettings:Secret"]!));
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
          issuer: _config["JwtSettings:Issuer"],
          audience: _config["JwtSettings:Audience"],
          claims: claims,
          expires: DateTime.Now.AddMinutes(Convert.ToInt32(_config["JwtSettings:ExpiryMinutes"])),
          signingCredentials: credentials);

      return new JwtSecurityTokenHandler().WriteToken(token);
   }

}
