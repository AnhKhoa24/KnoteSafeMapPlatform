using FluentResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Service.Auth.Common.Errors;
using Service.Auth.Common.Interface;
using Service.Auth.Context;
using Service.Auth.Contracts;

namespace Service.Auth.Controller;

[ApiController]
[Route("[controller]")]
public class AuthController : ControllerBase
{
   private readonly AuthDbContext _context;
   private readonly IAuthentication _authentication;

   public AuthController(AuthDbContext context, IAuthentication authentication)
   {
      _context = context;
      _authentication = authentication;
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

   [HttpGet]
   public async Task<IActionResult> Get()
   {
      return Ok(await _context.Users.ToListAsync());
   }
}