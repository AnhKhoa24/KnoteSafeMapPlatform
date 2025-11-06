using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using NotificationService.Context;
using NotificationService.Hubs;
using NotificationService.Models;

namespace NotificationService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationController : ControllerBase
{
   private readonly IHubContext<NotificationHub> _hubContext;
   private readonly NotificationContext _context;

   public NotificationController(IHubContext<NotificationHub> hubContext, NotificationContext context)
   {
      _hubContext = hubContext;
      _context = context;
   }


   [HttpPost("broadcast")]
   public async Task<IActionResult> Broadcast([FromBody] NotificationMessage message)
   {
      if (string.IsNullOrWhiteSpace(message.GroupCode))
         return BadRequest(new { error = "GroupCode is required" });

      await SaveMessgeInDB(message);
      
      await _hubContext.Clients
          .Group(message.GroupCode)
          .SendAsync("ReceiveNotification", message.Title, message.Content);

      Console.WriteLine($"[Broadcast] Sent to group: {message.GroupCode}");
      

      return Ok(new { success = true, group = message.GroupCode });
   }

   private async Task SaveMessgeInDB(NotificationMessage message)
   {
      var users = await _context.UserNotiGroups.Where(s => s.notificationGroup!.GroupCode == message.GroupCode).ToListAsync();

      var userMessages = users.Select(u => new UserMessage
      {
         UserId = u.UserId,
         Title = message.Title,
         Content = message.Content
      }).ToList();

      _context.UserMessages.AddRange(userMessages);
      await _context.SaveChangesAsync();
   }
}


