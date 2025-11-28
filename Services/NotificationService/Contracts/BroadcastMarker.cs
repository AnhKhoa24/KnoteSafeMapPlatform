namespace NotificationService.Contracts;

public record BroadcastMarker(
   string Id, string UserId, double Latitude, double Longitude, bool IsOnline, string? TypeUser, string? ConnectionId,
   DateTime? OnlineAt, DateTime? OfflineAt, DateTime CreatedAt);