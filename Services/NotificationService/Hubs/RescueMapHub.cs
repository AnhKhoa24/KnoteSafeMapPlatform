using Microsoft.AspNetCore.SignalR;
using NotificationService.Utils;
using NotificationService.Services;
using NotificationService.Contracts;

namespace NotificationService.Hubs;

public class RescueMapHub : Hub
{
   private readonly RescueMapHubService _service;

   public RescueMapHub(RescueMapHubService service)
   {
      _service = service;
   }

   public override async Task OnConnectedAsync()
   {
      var httpContext = Context.GetHttpContext();
      var userIdStr = httpContext?.Request.Query["userId"];
      Guid userId = userIdStr.ToString().ToGuid();

      await _service.UpsertConnection(userId, Context.ConnectionId);
      await Groups.AddToGroupAsync(Context.ConnectionId, RescueSettings.GroupName);

      Console.WriteLine($"[Group] Added {userIdStr} to group -> {RescueSettings.GroupName} with userId={userIdStr}");
      await base.OnConnectedAsync();
   }

   public override async Task OnDisconnectedAsync(Exception? exception)
   {
      Console.WriteLine($"[Client] Disconnected: {Context.ConnectionId}");

      var httpContext = Context.GetHttpContext();
      var userIdStr = httpContext?.Request.Query["userId"];
      Guid userId = userIdStr.ToString().ToGuid();

      await _service.OffConnectionOnRescueMap(userId, Context.ConnectionId);
      await base.OnDisconnectedAsync(exception);
   }
}

