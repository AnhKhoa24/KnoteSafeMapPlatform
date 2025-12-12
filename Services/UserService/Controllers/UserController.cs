using Microsoft.AspNetCore.Mvc;
using UserService.Context;
using Microsoft.EntityFrameworkCore;
using UserService.Utils;

namespace UserService.Controllers;

[ApiController]
[Route("[controller]")]
public class UserController : ControllerBase
{
   private readonly UserContext _context;

   public UserController(UserContext context)
   {
      _context = context;
   }
   [HttpGet]
   public async Task<IActionResult> GetInfor(Guid Id)
   {
      var user = await _context.Users.FirstOrDefaultAsync(f => f.Id == Id);
      if (user is null) return Problem(detail: "Tài khoản không tồn tại", statusCode: StatusCodes.Status404NotFound);

      var rescue = await _context.RecueUserOnMaps.FirstOrDefaultAsync(f => f.UserId == Id);

      return Ok(new
      {
         user,
         rescue
      });
   }
   // [HttpPost]
   // public async Task<IActionResult> RegisterRescuer()
   // {
      
   // }
}