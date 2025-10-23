using FluentResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Service.Auth.Common.Errors;
using Service.Auth.Common.Interface;
using Service.Auth.Context;
using Service.Auth.Contracts;
using Google.Apis.Auth;
using Service.Auth.Common.Utils;
using Service.Auth.Models;

namespace Service.Auth.Controller;

[ApiController]
[Route("[controller]")]
public class AuthController : ControllerBase
{
   private readonly AuthDbContext _context;
   private readonly IAuthentication _authentication;
   private readonly IConfiguration _config;

   public AuthController(AuthDbContext context, IAuthentication authentication, IConfiguration config)
   {
      _context = context;
      _authentication = authentication;
      _config = config;
   }

   [HttpPost("register")]
   public async Task<IActionResult> Register(RegisterRequest registerRequest)
   {
      Result<AuthenticationResult> result = await _authentication.Register(registerRequest);
      if (result.IsSuccess)
      {
         return Ok(result.Value);
      }

      var firstError = result.Errors.FirstOrDefault();

      if (firstError is DuplicationEmailError)
      {
         return Problem(statusCode: StatusCodes.Status409Conflict, detail: firstError.Message);
      }

      return Problem();
   }
   [HttpPost("add-role")]
   public async Task<IActionResult> AddRole(AddRoleRequest request)
   {
      Guid userId = Guid.Parse(request.UserId);
      var user = await _context.Users.FindAsync(userId);
      if (user is null)
      {
         return Problem(statusCode: StatusCodes.Status404NotFound, detail: "This user is not already.");
      }
      user.Roles.AddRange(Role.Admin.Roles);
      await _context.SaveChangesAsync();
      return Ok();
   }

   [HttpPost("login")]
   public async Task<IActionResult> Login(LoginRequest request)
   {
      Result<AuthenticationResult> result = await _authentication.Login(request);
      if (result.IsSuccess)
      {
         return Ok(result.Value);
      }

      var firstError = result.Errors.FirstOrDefault();

      if (firstError is InvalidUser)
      {
         return Problem(statusCode: StatusCodes.Status409Conflict, detail: firstError.Message);
      }

      return Problem();
   }


   [HttpPost("google")]
   public async Task<IActionResult> GoogleLogin(GoogleLoginRequest request)
   {
      GoogleJsonWebSignature.Payload payload;
      try
      {
         payload = await GoogleJsonWebSignature.ValidateAsync(request.IdToken, new GoogleJsonWebSignature.ValidationSettings
         {
            Audience = new[] { _config["Google:ClientId"]! }
         });
      }
      catch
      {
         return Unauthorized(new { message = "Google token không hợp lệ" });
      }
      var user = await _context.Users
          .Include(u => u.RefreshTokens)
          .FirstOrDefaultAsync(x => x.Email == payload.Email);

      RefreshToken refreshToken;

      if (user == null)
      {
         refreshToken = TokenGenerate.GenerateRefreshToken(request.IpAddress);

         user = new Models.User
         {
            Email = payload.Email,
            Username = payload.Email.Split('@')[0],
            FirstName = payload.GivenName ?? "",
            LastName = payload.FamilyName ?? "",
            PasswordHash = payload.JwtId,
            Provider = "Google",
            ProviderId = payload.Subject,
            Picture = payload.Picture,
            Roles = Role.User.Roles.ToList(),
            RefreshTokens = new List<RefreshToken> { refreshToken }
         };

         _context.Users.Add(user);
      }
      else
      {
         refreshToken = user.RefreshTokens.FirstOrDefault(rt => rt.IsActive)!;
         if (refreshToken == null)
         {
            refreshToken = TokenGenerate.GenerateRefreshToken(request.IpAddress);
            user.RefreshTokens.Add(refreshToken);
            _context.Users.Update(user);
         }
      }
      var accessToken = TokenGenerate.GenerateJwtToken(user, _config);

      await _context.SaveChangesAsync();

      return Ok(new AuthenticationGGResult(
          user.Username,
          user.FirstName,
          user.LastName,
          user.Picture ?? "",
          accessToken,
          refreshToken.Token
      ));
   }

}