using Microsoft.AspNetCore.Mvc;
using UserService.Context;
using Microsoft.EntityFrameworkCore;

namespace UserService.Controllers;

[ApiController]
[Route("[controller]")]
public class RescueController : ControllerBase
{
   private readonly UserContext _context;
   public RescueController(UserContext context)
   {
      _context = context;
   }
   [HttpGet]
   public async Task<IActionResult> GetRescue(Guid userId)
   {
      var rescue = await _context.Rescues
          .Where(s => s.VictimUserId == userId)
          .OrderByDescending(s => s.CreatedAt)
          .FirstOrDefaultAsync();

      return Ok();
   }
}