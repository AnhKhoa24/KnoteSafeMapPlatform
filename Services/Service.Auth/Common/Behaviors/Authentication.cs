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

   public async Task<Result<AuthenticationResult>> Login(LoginService request)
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

      string accessToken = TokenGenerate.GenerateJwtToken(user, _config);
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
          user.Picture ?? "No Picture",
          accessToken,
          newRefreshToken.Token
      );
   }


   public async Task<Result<RefreshTokenResult>> RefreshToken(RefreshTokenService request)
   {
      var isPermissionAccessToken = TokenGenerate.ValidateJwtToken(request.accessToken, _config);
      if (isPermissionAccessToken)
      {
         return new RefreshTokenResult(isPermissionAccessToken.ToString(), request.refreshToken, request.accessToken);
      }
      var refreshTokenToken = await _context.RefreshTokens
                                 .FirstOrDefaultAsync(x =>
                                    x.Token == request.refreshToken &&
                                    x.Expires > DateTime.UtcNow &&
                                    x.Revoked == null
                                 );

      if (refreshTokenToken is null)
      {
         return Result.Fail<RefreshTokenResult>(new[] { new InvalidRefreshToken() });
      }
      var user = await _context.Users.FindAsync(refreshTokenToken.UserId);
      if (user is null) return Result.Fail<RefreshTokenResult>(new[] { new InvalidRefreshToken() });
      var newAccessToken = TokenGenerate.GenerateJwtToken(user, _config);
      return new RefreshTokenResult(isPermissionAccessToken.ToString(), request.refreshToken, newAccessToken);
   }

   public async Task<Result<AuthenticationResult>> Register(RegisterService authenticationRequest)
   {
      if (await _context.Users.FirstOrDefaultAsync(f => f.Email == authenticationRequest.Email) is not null)
      {
         return Result.Fail<AuthenticationResult>(new[] { new DuplicationEmailError() });
      }

      var user = new User
      {
         FirstName = authenticationRequest.FirstName,
         LastName = authenticationRequest.LastName,
         Username = authenticationRequest.Email.Split('@')[0],
         Email = authenticationRequest.Email,
         PasswordHash = BCrypt.Net.BCrypt.HashPassword(authenticationRequest.Password),
         Roles = Role.User.Roles.ToList()
      };

      string accessToken = TokenGenerate.GenerateJwtToken(user, _config);
      var refreshToken = TokenGenerate.GenerateRefreshToken(authenticationRequest.IpAddress);

      user.RefreshTokens.Add(refreshToken);
      _context.Users.Add(user);
      await _context.SaveChangesAsync();

      return new AuthenticationResult
        (user.Id.ToString(),
         user.Username,
         user.FirstName,
         user.LastName,
         user.Picture ?? "No Picture",
         accessToken,
         refreshToken.Token);
   }

}
