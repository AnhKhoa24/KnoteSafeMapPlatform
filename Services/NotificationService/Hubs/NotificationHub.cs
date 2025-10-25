using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using NotificationService.Context;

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


         foreach (var group in groups)
         {
            await Groups.AddToGroupAsync(Context.ConnectionId, group);
            Console.WriteLine($"[Group] Added {Context.ConnectionId} to group: {group}");
         }
      }
      await base.OnConnectedAsync();
   }

   public override async Task OnDisconnectedAsync(Exception? exception)
   {
      Console.WriteLine($"[Client] Disconnected: {Context.ConnectionId}");
      await base.OnDisconnectedAsync(exception);
   }
}

