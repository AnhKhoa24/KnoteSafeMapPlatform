using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Rescuemap.consumer.Context;
using Rescuemap.consumer.Models;
using Rescuemap.consumer.Utils;
using Microsoft.AspNetCore.WebUtilities;
using Rescuemap.consumer.Contracts;
using System.Net.Mail;
using System.Net;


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
   public async Task UpdateLocation(string message)
   {
      await Task.CompletedTask;
      var req = JsonSerializer.Deserialize<UpdateLocation>(message);
      _logger.LogInformation("Processing message: {msg}", req);
      if (req is null) return;

      var kafkaConfig = new KafkaSettings();
      _config.GetSection("Kafka").Bind(kafkaConfig);

      var userRescueMap = await _context.RecueUserOnMaps.FirstOrDefaultAsync(s => s.UserId == req.UserId.ToGuid());
      if (userRescueMap is null) return;

      // if (userRescueMap.TypeUser is TypeUser.ToString())
      // {
      //    var rescue = await _context.Rescues.FirstOrDefaultAsync(s => s.RescueUserId == req.UserId.ToGuid());
      //    if (rescue is null) return;
      //    var victim = await _context.RecueUserOnMaps.FirstOrDefaultAsync(s => s.UserId == rescue.VictimUserId);
      //    if (victim is null) return;

      //    var (distanceValue, distanceUnit) = Distance.Distance2Point(req.Latitude, req.Longitude, victim.Latitude, victim.Longitude);
      //    double newDist = distanceUnit switch
      //    {
      //       "km" => distanceValue * 1000,
      //       _ => distanceValue
      //    };
      //    double oldDist = rescue.DistanceUnit switch
      //    {
      //       "km" => rescue.DistanceValue ?? 0 * 1000,
      //       _ => rescue.DistanceValue ?? 0
      //    };

      //    if (newDist <= oldDist / 2)
      //    {
      //       var noti = new
      //       {
      //          Rescuer = req,
      //          VictimId = victim,
      //          newDist = (distanceValue, distanceUnit),
      //          oldDist = (rescue.DistanceValue, rescue.DistanceUnit)
      //       };
      //       var userIds = new List<Guid>() { victim.UserId };
      //       await SendMsg(noti, userIds, kafkaConfig.Topic.Location);
      //    }
      // }
      // else if (userRescueMap.TypeUser is TypeUser.Victim)
      // {

      // }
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
      var userIds = new List<Guid>() { newMsg.ReceiverId };
      var sender = await _context.Users.FirstOrDefaultAsync(s => s.Id == newMsg.SenderId);

      var msg = new
      {
         newMsg,
         sender
      };

      await SendMsg(msg, userIds, kafkaConfig.Topic.InboxMessage);
   }
   public async Task AddRescue(string message)
   {
      var req = JsonSerializer.Deserialize<RescueRequest>(message);
      if (req is null) return;

      var typeUserReq = await _context.RecueUserOnMaps.FirstOrDefaultAsync(c => c.UserId == req.FromUserId.ToGuid());
      if (typeUserReq is null) return;

      if (typeUserReq.TypeUser == TypeUser.rescuer.ToString())
      {
         var rescuer = await _context.Users.FirstOrDefaultAsync(s => s.Id == req.FromUserId.ToGuid());
         var victim = await _context.Users.FirstOrDefaultAsync(s => s.Id == req.ToUserId.ToGuid());
         if (rescuer is null || victim is null) return;

         var victimOnMap = await _context.RecueUserOnMaps.FirstOrDefaultAsync(c => c.UserId == victim.Id);
         if (victimOnMap is null) return;
         var (distanceValue, distanceUnit) = Distance.Distance2Point(typeUserReq.Latitude, typeUserReq.Longitude, victimOnMap.Latitude, victimOnMap.Longitude);

         var newRescue = new Rescue
         {
            RescueUserId = rescuer.Id,
            RescueUserName = $"{rescuer.LastName} {rescuer.FirstName}",
            RescueUserPhone = rescuer.Phone,
            RescueUserMail = rescuer.Email,
            VictimUserId = victim.Id,
            VictimUserName = $"{victim.LastName} {victim.FirstName}",
            VictimUserPhone = victim.Phone,
            VictimUserMail = victim.Email,
            Status = RescueStatus.RequestedByRescuer.ToString(),
            DistanceValue = distanceValue,
            DistanceUnit = distanceUnit,
            Route = req.Route
         };

         await _context.Rescues.AddAsync(newRescue);
         await _context.SaveChangesAsync();
         await SendMessage(newRescue);
      }

      else if (typeUserReq.TypeUser == TypeUser.victim.ToString())
      {
         var rescuer = await _context.Users.FirstOrDefaultAsync(s => s.Id == req.ToUserId.ToGuid());
         var victim = await _context.Users.FirstOrDefaultAsync(s => s.Id == req.FromUserId.ToGuid());
         if (rescuer is null || victim is null) return;

         var rescuerOnMap = await _context.RecueUserOnMaps.FirstOrDefaultAsync(c => c.UserId == rescuer.Id);
         if (rescuerOnMap is null) return;
         var (distanceValue, distanceUnit) = Distance.Distance2Point(typeUserReq.Latitude, typeUserReq.Longitude, rescuerOnMap.Latitude, rescuerOnMap.Longitude);

         var newRescue = new Rescue
         {
            RescueUserId = rescuer.Id,
            RescueUserName = $"{rescuer.LastName} {rescuer.FirstName}",
            RescueUserPhone = rescuer.Phone,
            RescueUserMail = rescuer.Email,
            VictimUserId = victim.Id,
            VictimUserName = $"{victim.LastName} {victim.FirstName}",
            VictimUserPhone = victim.Phone,
            VictimUserMail = victim.Email,
            Status = RescueStatus.RequestedByVictim.ToString(),
            DistanceValue = distanceValue,
            DistanceUnit = distanceUnit,
            Route = req.Route
         };

         await _context.Rescues.AddAsync(newRescue);
         await _context.SaveChangesAsync();
         await SendMessage(newRescue);
      }
   }

   public async Task UpdateUserStatus(string message)
   {
      var req = JsonSerializer.Deserialize<UpdateUserOnMap>(message);
      if (req is null) return;

      _logger.LogInformation("Processing message: {msg}", req.userId);
      var rescueUserOnMap = await _context.RecueUserOnMaps.FirstOrDefaultAsync(s => s.UserId == req.userId.ToGuid());
      if (rescueUserOnMap is null) return;

      rescueUserOnMap.Latitude = req.latitude;
      rescueUserOnMap.Longitude = req.longitude;
      rescueUserOnMap.TypeUser = req.typeUser;
      rescueUserOnMap.OnStatus = req.onStatus;
      await _context.SaveChangesAsync();

      _logger.LogInformation($"[Successfully] Updated information for {req.userId}!");
      await SendNotification(rescueUserOnMap);


      if (rescueUserOnMap.OnStatus == true && rescueUserOnMap.TypeUser == TypeUser.victim.ToString())
      {
         var recentRescuer = await GetRecentList(rescueUserOnMap.UserId.ToString());
         if (recentRescuer is null) return;
         var victim = await _context.Users.FirstOrDefaultAsync(s => s.Id == rescueUserOnMap.UserId);
         if (victim is null) return;

         List<Guid> userIds = recentRescuer
            .Select(x => x.UserId.ToGuid())
            .ToList();

         var forMe = recentRescuer.Select(s => new
         {
            s.UserId,
            s.Distance,
            s.DistanceUnit
         }).ToList();

         var msg = new
         {
            victim = new
            {
               victim.FirstName,
               victim.LastName,
               rescueUserOnMap.Latitude,
               rescueUserOnMap.Longitude
            },
            rescuer = forMe,
         };

         await SendMsg(msg, userIds, "recentSOS");
      }
   }

   private async Task<List<RecentUser>?> GetRecentList(string userId, double radius = 15, string type = "rescuer", int page = 1, int pageSize = 20)
   {
      try
      {
         var baseUrl = _config["ServiceApis:UserService"];
         var url = QueryHelpers.AddQueryString(
            $"{baseUrl}/UserOnMapInfomation/recentRescue",
            new Dictionary<string, string?>
            {
               ["userId"] = userId,
               ["radius"] = radius.ToString(),
               ["type"] = type,
               ["page"] = page.ToString(),
               ["pageSize"] = pageSize.ToString(),
            }
         );
         var client = _http.CreateClient("ServiceApis");
         var response = await client.GetAsync(url);
         response.EnsureSuccessStatusCode();
         return await response.Content.ReadFromJsonAsync<List<RecentUser>>();
      }
      catch (Exception ex)
      {
         _logger.LogError(ex, "GetRecentList failed");
         return null;
      }
   }

   public async Task ChangeRescueStatus(string message)
   {
      var req = JsonSerializer.Deserialize<UpdateStatusRescue>(message);
      if (req is null) return;

      var rescue = await _context.Rescues.FirstOrDefaultAsync(s => s.Id == req.RescueId.ToGuid());
      if (rescue is null) return;


      var currentStatus = rescue.Status.ToEnum();
      if (currentStatus is RescueStatus.Unknown) return;
      if (currentStatus is RescueStatus.Completed or RescueStatus.Cancelled) return;

      if (req.IsNext)
      {
         var nextStatus = RescueLogical.Transit(currentStatus, RescueEvent.Accept);
         if (nextStatus is RescueStatus.Unknown) return;
         rescue.Status = nextStatus.ToString();
      }
      else
      {
         var nextStatus = RescueLogical.Transit(currentStatus, RescueEvent.Cancel);
         if (nextStatus is RescueStatus.Unknown) return;
         rescue.Status = nextStatus.ToString();
         rescue.CancelReason = req.CancelReason;
      }

      rescue.UpdatedAt = DateTime.UtcNow;
      await _context.SaveChangesAsync();

      var kafkaConfig = new KafkaSettings();
      _config.GetSection("Kafka").Bind(kafkaConfig);
      var userIds = new List<Guid>() { rescue.RescueUserId, rescue.VictimUserId };

      await SendMsg(rescue, userIds, kafkaConfig.Topic.UpdateRescue);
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

   public async Task OfflineBussiness(string message)
   {
      var req = JsonSerializer.Deserialize<OfflineBussiness>(message);
      if (req is null) return;

      var user = await _context.RecueUserOnMaps.FirstOrDefaultAsync(s => s.UserId == req.UserId);
      if (user is null) return;

      var userdefault = await _context.Users.FirstOrDefaultAsync(s => s.Id == req.UserId);
      if (userdefault is null) return;

      var rescues = await _context.Rescues
         .Where(r =>
            (r.VictimUserId == user.UserId || r.RescueUserId == user.UserId) &&
            r.Status != RescueStatus.Completed.ToString() &&
            r.Status != RescueStatus.Cancelled.ToString()
         )
         .OrderByDescending(r => r.CreatedAt)
         .ToListAsync();

      var body = BuildRescueMailBody($"{userdefault.LastName} {userdefault.FirstName}", rescues);

      await SendMailAsync(new MailRequest(
         userdefault.Email!,
         $"🚑 Bạn có {rescues.Count} phiên cứu hộ đang diễn ra",
         body,
         IsHtml: true
      ));
   }
   private static string BuildRescueMailBody(string fullName, List<Rescue> rescues)
   {
      var rows = string.Join("", rescues.Select(r => $@"
      <tr>
         <td>{r.CreatedAt:dd/MM/yyyy HH:mm}</td>
         <td>{r.RescueUserName}</td>
         <td>{r.Status}</td>
         <td>{r.DistanceValue?.ToString("0.##")} {r.DistanceUnit}</td>
      </tr>
   "));

      return $@"
   <div style='font-family:Arial,sans-serif'>
      <h2>🚨 Cảnh báo cứu hộ</h2>
      <p>Xin chào <b>{fullName}</b>,</p>

      <p>Bạn hiện đang có <b>{rescues.Count}</b> phiên cứu hộ đang diễn ra:</p>

      <table border='1' cellpadding='8' cellspacing='0'.bp style='border-collapse:collapse;width:100%'>
         <thead style='background:#f2f2f2'>
            <tr>
               <th>Thời gian</th>
               <th>Người cứu hộ</th>
               <th>Trạng thái</th>
               <th>Khoảng cách</th>
            </tr>
         </thead>
         <tbody>
            {rows}
         </tbody>
      </table>

      <p style='margin-top:16px'>
  Vui lòng mở 
  <a href='https://khoatech.com'
     target='_blank'
     style='color:#2563eb;text-decoration:underline;font-weight:600'>
     ứng dụng Rescue Map
  </a>
  để theo dõi chi tiết.
</p>
      <hr />
      <small>RescueMap | khoatech.com – Hệ thống hỗ trợ khẩn cấp</small>
   </div>
   ";
   }

   private async Task SendMailAsync(MailRequest mail)
   {
      try
      {
         var smtp = new SmtpClient(
            _config["Mail:Smtp"],
            int.Parse(_config["Mail:Port"]!)
         )
         {
            Credentials = new NetworkCredential(
               _config["Mail:User"],
               _config["Mail:Password"]
            ),
            EnableSsl = true
         };

         var message = new MailMessage
         {
            From = new MailAddress(_config["Mail:From"]!),
            Subject = mail.Subject,
            Body = mail.Body,
            IsBodyHtml = mail.IsHtml
         };

         message.To.Add(mail.To);

         await smtp.SendMailAsync(message);

         _logger.LogInformation("Mail sent to {to}", mail.To);
      }
      catch (Exception ex)
      {
         _logger.LogError(ex, "SendMailAsync failed");
      }
   }
}
