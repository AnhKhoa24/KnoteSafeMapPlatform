using System.Dynamic;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Rescuemap.consumer.Context;
using Rescuemap.consumer.Models;
using Rescuemap.consumer.Utils;

namespace Rescuemap.consumer.Services;

public class KafkaConsumerService
{
   private readonly RescueContext _context;
   private readonly ILogger<KafkaConsumerService> _logger;
   private readonly IHttpClientFactory _http;
   private readonly IConfiguration _config;

   public KafkaConsumerService(ILogger<KafkaConsumerService> logger, RescueContext context, IHttpClientFactory http, IConfiguration config)
   {
      _logger = logger;
      _context = context;
      _http = http;
      _config = config;
   }
   public async Task SendMessge(string message)
   {
      var req = JsonSerializer.Deserialize<SendMessageReq>(message);
      _logger.LogInformation("Processing message: {msg}", req);
      var newMsg = new InboxMessage
      {
         Id = req!.Id.ToGuid(),
         SenderId = req.SenderId.ToGuid(),
         ReceiverId = req.ReceiverId.ToGuid(),
         Content = req.Content,
         Seen = false,
         SeenAt = req.SeenAt,
         CreatedAt = req.CreatedAt
      };
      await _context.InboxMessages.AddAsync(newMsg);
      await _context.SaveChangesAsync();

      var kafkaConfig = new KafkaSettings();
         _config.GetSection("Kafka").Bind(kafkaConfig);
      var userIds = new List<Guid>(){newMsg.ReceiverId};
      var sender = await _context.Users.FirstOrDefaultAsync(s => s.Id == newMsg.SenderId);

      var msg = new
      {
         newMsg, sender
      };

      await SendMsg(msg, userIds, kafkaConfig.Topic.InboxMessage);
   }
   public async Task AddRescue(string message)
   {
      var req = JsonSerializer.Deserialize<RescueRequest>(message);
      if (req is null) return;

      var rescueUser = await _context.Users.FirstOrDefaultAsync(s => s.Id == req.RescueUserId.ToGuid());
      var victimUser = await _context.Users.FirstOrDefaultAsync(s => s.Id == req.VictimUserId.ToGuid());

      if (rescueUser is null || victimUser is null)
      {
         return;
      }
      var newRescue = new Rescue
      {
         RescueUserId = rescueUser.Id,
         RescueUserName = $"{rescueUser.LastName} {rescueUser.FirstName}",
         RescueUserPhone = rescueUser.Phone,
         RescueUserMail = rescueUser.Email,
         VictimUserId = victimUser.Id,
         VictimUserName = $"{victimUser.LastName} {victimUser.FirstName}",
         VictimUserPhone = victimUser.Phone,
         VictimUserMail = victimUser.Email,
         Status = RescueStatus.Pending,
         DistanceValue = req.DistanceValue,
         DistanceUnit = req.DistanceUnit,
         Route = req.Route
      };

      await _context.Rescues.AddAsync(newRescue);
      await _context.SaveChangesAsync();
      await SendMessage(newRescue);
      return;
   }

   public async Task HandleMessageAsync(string message)
   {
      var req = JsonSerializer.Deserialize<UpdateUserOnMap>(message);
      if (req is null) return;

      _logger.LogInformation("Processing message: {msg}", req.userId);
      var userId = req.userId.ToGuid();
      var rescueUserOnMap = await _context.RecueUserOnMaps.FirstOrDefaultAsync(s => s.UserId == userId);
      if (rescueUserOnMap is not null)
      {
         rescueUserOnMap.Latitude = req.latitude;
         rescueUserOnMap.Longitude = req.longitude;
         rescueUserOnMap.TypeUser = req.typeUser;
         await _context.SaveChangesAsync();
         _logger.LogInformation($"[Successfully] Updated information for {req.userId}!");
         await SendNotification(rescueUserOnMap);

      }
      else
      {
         _logger.LogInformation("This user is not exits!");
      }
   }
   public async Task ChangeStatus(string message)
   {
      var req = JsonSerializer.Deserialize<UpdateStatusRescue>(message);
      if (req is null) return;

      var rescue = await _context.Rescues.FirstOrDefaultAsync(s => s.Id == req.rescueId.ToGuid());
      if (rescue is not null)
      {
         rescue.Status = req.status ?? rescue.Status;
         rescue.UpdatedAt = DateTime.UtcNow;
         rescue.Confirm = req.confirm ?? rescue.Confirm;
         rescue.ConfirmAt = req.confirm != null ? DateTime.UtcNow : rescue.ConfirmAt;
         await _context.SaveChangesAsync();

         var kafkaConfig = new KafkaSettings();
         _config.GetSection("Kafka").Bind(kafkaConfig);
         var userIds = new List<Guid>(){rescue.RescueUserId, rescue.VictimUserId};

         await SendMsg(rescue, userIds, kafkaConfig.Topic.UpdateRescue);
      }
   }
   private async Task SendMsg(Object message, List<Guid> userIds, string eventName, string typeConnection = "rescuemap")
   {
      try
      {
         var url = _config["ServiceApis:sendMessage"];
         var client = _http.CreateClient("ServiceApis");

         var payload = new
         {
            userIds,
            typeConnection,
            eventName,
            message
         };
         var response = await client.PostAsJsonAsync(url, payload);
         _logger.LoggerRes(response);

      }
      catch (Exception ex)
      {
         _logger.LogError(ex, "Unexpected error when call Notification Service.");
      }
   }
   private async Task SendMessage(Rescue req)
   {
      try
      {
         var url = _config["ServiceApis:sendMessage"];
         var client = _http.CreateClient("ServiceApis");

         var payload = new Dictionary<string, object>
         {
            ["userIds"] = new string[] { req.RescueUserId.ToString(), req.VictimUserId.ToString() },
            ["typeConnection"] = "rescuemap",
            ["eventName"] = "AddRescue",
            ["message"] = req
         };

         var response = await client.PostAsJsonAsync(url, payload);

         if (response.IsSuccessStatusCode)
         {
            _logger.LogInformation("Notification sent successfully to external API.");
         }
         else
         {
            _logger.LogWarning("Failed to send notification. Status: {status}", response.StatusCode);
         }
      }
      catch (HttpRequestException ex)
      {
         _logger.LogWarning(ex, "Could not send notification, connection failed.");
      }
      catch (Exception ex)
      {
         _logger.LogError(ex, "Unexpected error when sending notification.");
      }
   }

   private async Task SendNotification(RecueUserOnMap rescueUserOnMap)
   {
      try
      {
         var url = _config["ServiceApis:Notification"];
         var client = _http.CreateClient("ServiceApis");

         var response = await client.PostAsJsonAsync(url, rescueUserOnMap);
         if (response.IsSuccessStatusCode)
         {
            _logger.LogInformation("Notification sent successfully to external API.");
         }
         else
         {
            _logger.LogWarning("Failed to send notification. Status: {status}", response.StatusCode);
         }
      }
      catch (HttpRequestException ex)
      {
         _logger.LogWarning(ex, "Could not send notification, connection failed.");
      }
      catch (Exception ex)
      {
         _logger.LogError(ex, "Unexpected error when sending notification.");
      }
   }
}
