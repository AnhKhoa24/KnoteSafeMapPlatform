using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using NotificationService.Hubs;
using NotificationService.Models;

namespace NotificationService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationController : ControllerBase
{
   private readonly IHubContext<NotificationHub> _hubContext;

   public NotificationController(IHubContext<NotificationHub> hubContext)
   {
      _hubContext = hubContext;
   }


   [HttpPost("broadcast")]
   public async Task<IActionResult> Broadcast([FromBody] NotificationMessage message)
   {
      if (string.IsNullOrWhiteSpace(message.GroupCode))
         return BadRequest(new { error = "GroupCode is required" });

      await _hubContext.Clients
          .Group(message.GroupCode)
          .SendAsync("ReceiveNotification", message.Title, message.Content);

      Console.WriteLine($"[Broadcast] Sent to group: {message.GroupCode}");

      return Ok(new { success = true, group = message.GroupCode });
   }

}


