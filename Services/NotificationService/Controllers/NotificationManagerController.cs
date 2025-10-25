using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotificationService.Context;

namespace NotificationService.Controllers;

[ApiController]
[Route("noti-manager")]
public class NotificationManagerController : ControllerBase
{
   private readonly NotificationContext _context;

   public NotificationManagerController(NotificationContext context)
   {
      _context = context;
   }

   [HttpPost("getGroup")]
   public async Task<IActionResult> GetGroup()
   {
      return Ok(await _context.NotificationGroups.ToListAsync());
   }
}


