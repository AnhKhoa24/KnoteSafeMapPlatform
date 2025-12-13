namespace Rescuemap.consumer.Utils;

public static class Distance
{
   public static (double, string) Distance2Point(double lat1, double lon1, double lat2, double lon2)
   {
      const double R = 6371; 

      double dLat = ToRadians(lat2 - lat1);
      double dLon = ToRadians(lon2 - lon1);

      lat1 = ToRadians(lat1);
      lat2 = ToRadians(lat2);

      double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                 Math.Cos(lat1) * Math.Cos(lat2) *
                 Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

      double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

      double kc = R * c;
      return kc >= 1 ? (kc, "km"): (kc*1000,"m");
   
   }

   private static double ToRadians(double angle)
   {
      return Math.PI * angle / 180.0;
   }

}