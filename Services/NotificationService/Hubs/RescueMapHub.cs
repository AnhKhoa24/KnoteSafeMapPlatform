using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using NotificationService.Context;
using NotificationService.Models;
using NotificationService.Utils;

namespace NotificationService.Hubs;

public class RescueMapHub : Hub
{
   public override async Task OnConnectedAsync()
   {
      var httpContext = Context.GetHttpContext();
      using var scope = httpContext!.RequestServices.CreateScope();
      var db = scope.ServiceProvider.GetRequiredService<NotificationContext>();
      var userIdStr = httpContext?.Request.Query["userId"];
      Console.WriteLine($"[Client] Connecting: {Context.ConnectionId}, userId = {userIdStr}");

      Guid userId = userIdStr.ToString().ToGuid();
      string groupName = "rescuemap";
      await UpsertConnection(db, userId, groupName);

      await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
      Console.WriteLine($"[Group] Added {Context.ConnectionId} to group: {groupName}");
      await base.OnConnectedAsync();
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
   private async Task UpsertConnection(NotificationContext db, Guid userId, string groupName)
   {
      var connection = await db.UserConnections.FirstOrDefaultAsync(u => u.UserId == userId && u.GroupName == groupName);
      if (connection is not null)
      {
         connection.IsActive = true;
         connection.ConnectedAt = DateTime.UtcNow;
         connection.ConnectionId = Context.ConnectionId;
         await db.SaveChangesAsync();
      }
      else
      {
         var newConnection = new UserConnection
         {
            UserId = userId,
            IsActive = true,
            ConnectedAt = DateTime.UtcNow,
            ConnectionId = Context.ConnectionId,
            GroupName = groupName
         };
         await db.UserConnections.AddAsync(newConnection);
         await db.SaveChangesAsync();
      }
   }
}

