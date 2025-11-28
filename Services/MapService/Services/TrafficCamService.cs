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

      public async Task<List<TrafficCamResponse>> GetAllAsync()
      {
         var projection = Builders<TrafficCam>.Projection.Expression(cam =>
             new TrafficCamResponse(
                 cam.Id!,
                 cam.Description,
                 cam.Latitude,
                 cam.Longitude,
                 cam.camId,
                 cam.maquan,
                 cam.tenquan
             )
         );

         var result = await _trafficCams
             .Find(_ => true)
             .Project(projection)
             .ToListAsync();

         return result;
      }

      public async Task<List<TrafficCam>> GetNearPointAsync(double lat, double lng, double radiusMeters)
      {
         double latOffset = (radiusMeters / 111320f);
         double lngOffset = (radiusMeters / (111320f * Math.Cos(lat * Math.PI / 180)));

         double minLat = lat - latOffset;
         double maxLat = lat + latOffset;
         double minLng = lng - lngOffset;
         double maxLng = lng + lngOffset;

         return await _trafficCams.Find(cam =>
             cam.Latitude >= minLat && cam.Latitude <= maxLat &&
             cam.Longitude >= minLng && cam.Longitude <= maxLng
         ).ToListAsync();
      }

      public async Task<List<TrafficCam>> GetCamerasAlongRouteAsync(List<RoutePoint> points, double radiusMeters = 50)
      {
         var result = new Dictionary<string, TrafficCam>();

         foreach (var p in points)
         {
            var cams = await GetNearPointAsync(p.lat, p.lng, radiusMeters);

            foreach (var cam in cams)
            {
               if (!result.ContainsKey(cam.camId!))
                  result[cam.camId!] = cam;
            }
         }

         return result.Values.ToList();
      }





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
