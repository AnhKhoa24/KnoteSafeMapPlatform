using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using NotificationService.Context;
using NotificationService.Contracts;
using NotificationService.Hubs;
using NotificationService.Models;
using NotificationService.Utils;

namespace NotificationService.Controllers;

[ApiController]
[Route("[controller]")]
public class RescueMapController : ControllerBase
{
   private readonly IHubContext<RescueMapHub> _hubContext;
   private readonly NotificationContext _context;

   public RescueMapController(IHubContext<RescueMapHub> hubContext, NotificationContext context)
   {
      _hubContext = hubContext;
      _context = context;
   }


   [HttpPost("broadcast-marker")]
   public async Task<IActionResult> BroadcastMarker(BroadcastMarker message)
   {
      string groupName = "rescuemap";
      var userId = message.UserId.ToGuid();
      var userConnection = await _context.UserConnections.FirstOrDefaultAsync(s => s.UserId == userId && s.GroupName == groupName && s.IsActive == true);
      if (userConnection is not null)
      {
         await _hubContext.Clients
            .GroupExcept(groupName, new[] { userConnection.ConnectionId })
            .SendAsync("UpSertMarker", message);
      }
      else
      {
         await _hubContext.Clients
          .Group(groupName)
          .SendAsync("UpSertMarker", message);
      }

      return Ok(message);
   }
}


