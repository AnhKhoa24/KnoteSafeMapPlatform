using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using NotificationService.Context;
using NotificationService.Models;

namespace NotificationService.Hubs;

public class NotificationHub : Hub
{
   public override async Task OnConnectedAsync()
   {
      var httpContext = Context.GetHttpContext();
      var userIdStr = httpContext?.Request.Query["userId"];

      Console.WriteLine($"[Client] Connected: {Context.ConnectionId}, userId = {userIdStr}");

      if (Guid.TryParse(userIdStr, out var userId))
      {
         using var scope = httpContext!.RequestServices.CreateScope();
         var db = scope.ServiceProvider.GetRequiredService<NotificationContext>();

         var groups = await db.UserNotiGroups
            .Where(ug => ug.UserId == userId)
            .Include(ug => ug.notificationGroup)
            .Select(ug => ug.notificationGroup!.GroupCode)
            .ToListAsync();

         await AddUserConnection(userId, db);

         foreach (var group in groups)
         {
            await Groups.AddToGroupAsync(Context.ConnectionId, group);
            Console.WriteLine($"[Group] Added {Context.ConnectionId} to group: {group}");
         }
      }
      await base.OnConnectedAsync();
   }

   private async Task AddUserConnection(Guid userId, NotificationContext db)
   {
      var newUserConnection = new UserConnection
      {
         UserId = userId,
         ConnectionId = Context.ConnectionId,
      };
      await db.UserConnections.AddAsync(newUserConnection);
      await db.SaveChangesAsync();
   }

   public override async Task OnDisconnectedAsync(Exception? exception)
   {
      Console.WriteLine($"[Client] Disconnected: {Context.ConnectionId}");
      var httpContext = Context.GetHttpContext();
      using var scope = httpContext!.RequestServices.CreateScope();
      var db = scope.ServiceProvider.GetRequiredService<NotificationContext>();

      var connection = await db.UserConnections.FirstOrDefaultAsync(u => u.ConnectionId == Context.ConnectionId);
      if (connection != null)
      {
         connection.IsActive = false;
         connection.DisconnectedAt = DateTime.UtcNow;
         await db.SaveChangesAsync();
      }

      await base.OnDisconnectedAsync(exception);
   }
}

