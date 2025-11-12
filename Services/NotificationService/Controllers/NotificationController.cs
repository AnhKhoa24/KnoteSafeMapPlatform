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
   public async Task<IActionResult> Broadcast(NotificationMessage message)
   {
      if (message.groupCodes == null || !message.groupCodes.Any())
      {
         return Problem(
           detail: "GroupCodes is required",
           statusCode: StatusCodes.Status400BadRequest,
           title: "Invalid Request"
        );
      }
      foreach (var group in message.groupCodes)
      {
         if (group.members == null || !group.members.Any())
         {
            await _hubContext.Clients
                        .Group(group.group)
                        .SendAsync("ReceiveNotification", message.title, message.content);

            Console.WriteLine($"[Broadcast] Sent to group: {group.group}");
         }
         else
         {
            var connections = await _context.UserConnections
                  .Where(s => group.members.Contains(s.UserId.ToString()) && s.IsActive)
                  .ToListAsync();


            foreach (var conn in connections)
            {
               await _hubContext.Clients
                   .Client(conn.ConnectionId)
                   .SendAsync("ReceiveNotification", message.title, message.content);
               Console.WriteLine($"[Broadcast] Sent to Client: {conn.ConnectionId}");
            }
         }
      }

      var userReceiver = await UserReceiver(message);
      await SaveMsg(message, userReceiver);

      return Ok(new { success = true, send = userReceiver, group = message.groupCodes.Select(s=>s.group).ToList()});
   }

   private async Task SaveMsg(NotificationMessage message, List<Guid> userReceiver)
   {
      var userMessages = userReceiver.Select(u => new UserMessage
      {
         UserId = u,
         Title = message.title,
         Content = message.content
      }).ToList();

      _context.UserMessages.AddRange(userMessages);
      await _context.SaveChangesAsync();
   }

   private async Task<List<Guid>> UserReceiver(NotificationMessage message)
   {
      var groupNotMember = message.groupCodes.Where(s => s.members == null || !s.members.Any()).Select(c => c.group).ToList();
      var users = await _context.UserNotiGroups
            .Where(s => groupNotMember.Contains(s.notificationGroup!.GroupCode))
            .Select(c => c.UserId)
            .ToListAsync();

      var groupHaveMember = message.groupCodes.Where(s => s.members.Any()).ToList();
      var allMemberGuids = message.groupCodes
            .Where(g => g.members.Any())
            .SelectMany(g => g.members)
            .Select(m => Guid.TryParse(m, out var UserId) ? UserId : Guid.Empty)
            .ToList();

      return users.Concat(allMemberGuids).Distinct().ToList();
   }
}


