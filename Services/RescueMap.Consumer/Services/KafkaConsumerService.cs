using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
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

   public async Task HandleMessageAsync(UpdateUserOnMap message)
   {
      _logger.LogInformation("Processing message: {msg}", message.userId);

      var userId = message.userId.ToGuid();
      var rescueUserOnMap = await _context.RecueUserOnMaps.FirstOrDefaultAsync(s => s.UserId == userId);
      if (rescueUserOnMap is not null)
      {
         rescueUserOnMap.Latitude = message.latitude;
         rescueUserOnMap.Longitude = message.longitude;
         rescueUserOnMap.TypeUser = message.typeUser;
         await _context.SaveChangesAsync();
         _logger.LogInformation($"[Successfully] Updated information for {message.userId}!");
         await SendNotification(rescueUserOnMap);

      }
      else
      {
         _logger.LogInformation("This user is not exits!");
      }
   }

   private async Task SendNotification(RecueUserOnMap rescueUserOnMap)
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
}
