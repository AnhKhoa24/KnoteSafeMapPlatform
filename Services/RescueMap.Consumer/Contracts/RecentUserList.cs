namespace Rescuemap.consumer.Contracts;

public record RecentUser(
   string Id,
   string UserId,
   double Latitude,
   double Longitude,
   bool IsOnline,
   string? TypeUser,
   bool? OnStatus,
   DateTime? OnlineAt,
   DateTime? OfflineAt,
   double Distance,
   string DistanceUnit,
   string? FirstName,
   string? LastName,
   string? Email,
   string? Phone,
   string? Picture);
