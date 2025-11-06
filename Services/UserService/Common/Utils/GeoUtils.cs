namespace UserService.Common.Utils;
public static class GeoUtils
{
   public static double CalculateDistanceKm(double lat1, double lon1, double lat2, double lon2)
   {
      const double EarthRadiusKm = 6371.0;

      var dLat = DegreesToRadians(lat2 - lat1);
      var dLon = DegreesToRadians(lon2 - lon1);

      var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
              Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
              Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

      var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
      return EarthRadiusKm * c;
   }
   private static double DegreesToRadians(double deg)
   {
      return deg * Math.PI / 180.0;
   }
   public static bool IsWithin1Km(double lat1, double lon1, double lat2, double lon2)
   {
      return CalculateDistanceKm(lat1, lon1, lat2, lon2) <= 1.0;
   }
}
