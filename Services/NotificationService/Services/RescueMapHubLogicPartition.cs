using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using NotificationService.Context;
using NotificationService.Contracts;
using NotificationService.Hubs;
using NotificationService.Models;

namespace NotificationService.Services;

public class RescueMapHubService
{
   private readonly NotificationContext _db;
   private readonly IHubContext<RescueMapHub> _hubContext;
   private readonly IHttpClientFactory _http;
   private readonly IConfiguration _config;

   public RescueMapHubService(NotificationContext db, IHubContext<RescueMapHub> hubContext, IHttpClientFactory http, IConfiguration config)
   {
      _db = db;
      _hubContext = hubContext;
      _http = http;
      _config = config;
   }

   public async Task UpsertConnection(Guid userId, string connectionId)
   {
      await UpsertUserConnection(userId, connectionId);

      await UpdateRecueUserOnMaps(userId, connectionId);

      await _db.SaveChangesAsync();
   }
   private async Task UpsertUserConnection(Guid userId, string connectionId)
   {
      var connection = await _db.UserConnections
                .FirstOrDefaultAsync(u => u.UserId == userId && u.Type == RescueSettings.GroupName);

      if (connection is not null)
      {
         connection.IsActive = true;
         connection.ConnectedAt = DateTime.UtcNow;
         connection.ConnectionId = connectionId;
      }
      else
      {
         var newConnection = new UserConnection
         {
            UserId = userId,
            IsActive = true,
            ConnectedAt = DateTime.UtcNow,
            ConnectionId = connectionId,
            Type = RescueSettings.GroupName
         };

         await _db.UserConnections.AddAsync(newConnection);
      }
   }

   private async Task UpdateRecueUserOnMaps(Guid userId, string connectionId)
   {
      var user = await _db.RecueUserOnMaps.FirstOrDefaultAsync(u => u.UserId == userId);
      if (user != null)
      {
         user.IsOnline = true;
         user.OnlineAt = DateTime.UtcNow;
         user.ConnectionId = connectionId;
      }
      if (user is { OnStatus: true })
      {
         await _hubContext.Clients
            .GroupExcept(RescueSettings.GroupName, new[] { connectionId })
            .SendAsync(RescueSettings.ActionWhenOnlineEvent, user);
      }
   }

   public async Task OffConnectionOnRescueMap(Guid userId, string ConnectionId)
   {
      var connection = await _db.UserConnections.FirstOrDefaultAsync(u => u.ConnectionId == ConnectionId);
      if (connection is not null)
      {
         connection.IsActive = false;
         connection.DisconnectedAt = DateTime.UtcNow;
      }

      var user = await _db.RecueUserOnMaps.FirstOrDefaultAsync(u => u.UserId == userId);
      if (user != null)
      {
         user.IsOnline = false;
         user.OfflineAt = DateTime.UtcNow;

      }
      await _hubContext.Clients
          .GroupExcept(RescueSettings.GroupName, new[] { ConnectionId })
          .SendAsync(RescueSettings.ActionWhenOfflineEvent, user);

      await _db.SaveChangesAsync();

      _ = Task.Run(() => OfflineBussiness(userId)); 
   }

   private async Task OfflineBussiness(Guid userId)
   {
      try
      {
         var url = _config["ServiceApis:UserService"] + "/UserOnMap/userOffline";
         if (string.IsNullOrWhiteSpace(url))
            throw new InvalidOperationException("SendMessage API URL is not configured");

         var client = _http.CreateClient("ServiceApis");

         var payload = new
         {
            UserId = userId
         };
         var response = await client.PostAsJsonAsync(url, payload);
         if (!response.IsSuccessStatusCode)
         {
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"SendMsg failed: {response.StatusCode} - {content}");
         }
      }
      catch (Exception)
      {
         Console.WriteLine($"Call to UserServiceError");
      }
   }
}
