using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MapService.Models;

namespace MapService.Services
{
   public class TrafficCamService
   {
      private readonly IMongoCollection<TrafficCam> _trafficCams;

      public TrafficCamService(IOptions<MongoSettings> mongoSettings)
      {
         var client = new MongoClient(mongoSettings.Value.ConnectionString);
         var database = client.GetDatabase(mongoSettings.Value.DatabaseName);
         _trafficCams = database.GetCollection<TrafficCam>(mongoSettings.Value.TrafficCamCollection);
      }

      public async Task<List<TrafficCam>> GetAllAsync() =>
          await _trafficCams.Find(_ => true).ToListAsync();

      public async Task<TrafficCam> GetByIdAsync(string id) =>
          await _trafficCams.Find(cam => cam.Id == id).FirstOrDefaultAsync();

      public async Task<List<TrafficCam>> GetInBoundsAsync(double minLat, double maxLat, double minLng, double maxLng)
      {
         return await _trafficCams
             .Find(cam => cam.Latitude >= minLat && cam.Latitude <= maxLat &&
                          cam.Longitude >= minLng && cam.Longitude <= maxLng)
             .ToListAsync();
      }
    }

   public class MongoSettings
   {
      public string? ConnectionString { get; set; }
      public string? DatabaseName { get; set; }
      public string? TrafficCamCollection { get; set; }
   }
}
