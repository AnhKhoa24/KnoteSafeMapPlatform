using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using NotificationService.Context;
using NotificationService.Contracts;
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

         await AddUserConnection(userId, Context.ConnectionId, db);

         foreach (var group in groups)
         {
            await Groups.AddToGroupAsync(Context.ConnectionId, group);
            Console.WriteLine($"[Group] Added {Context.ConnectionId} to group: {group}");
         }
      }
      await base.OnConnectedAsync();
   }

   private async Task AddUserConnection(Guid userId, string ConnectionId, NotificationContext db)
   {
      var userConnection = await db.UserConnections.FirstOrDefaultAsync(
         s => s.UserId == userId 
         && s.Type == NotificationSettings.GroupName
         && s.CreatedAt.Date == DateTime.UtcNow.Date);

      if (userConnection is not null)
      {
         userConnection.ConnectedAt = DateTime.UtcNow;
         userConnection.ConnectionId = ConnectionId;
         userConnection.IsActive = true;
      }
      else
      {
         var newUserConnection = new UserConnection
         {
            UserId = userId,
            ConnectionId = ConnectionId,
            Type = NotificationSettings.GroupName
         };
         await db.UserConnections.AddAsync(newUserConnection);
      }
      await db.SaveChangesAsync();
   }

   public override async Task OnDisconnectedAsync(Exception? exception)
   {
      Console.WriteLine($"[Client] Disconnected: {Context.ConnectionId}");
      var httpContext = Context.GetHttpContext();
      using var scope = httpContext!.RequestServices.CreateScope();
      var db = scope.ServiceProvider.GetRequiredService<NotificationContext>();

      var connection = await db.UserConnections.FirstOrDefaultAsync(
         u => u.ConnectionId == Context.ConnectionId);

      if (connection != null)
      {
         var durationCount = DateTime.UtcNow - connection.ConnectedAt;
         connection.duration = (connection.duration ?? 0) + (long)durationCount.TotalMilliseconds;
         connection.IsActive = false;
         connection.DisconnectedAt = DateTime.UtcNow;
         await db.SaveChangesAsync();
      }
      await base.OnDisconnectedAsync(exception);
   }
}

