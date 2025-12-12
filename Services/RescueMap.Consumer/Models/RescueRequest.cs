namespace Rescuemap.consumer.Models;
public record RescueRequest(string RescueUserId, string VictimUserId, double DistanceValue, string DistanceUnit,
   string Route);

public record UpdateStatusRescue(string rescueId, string? status, bool? confirm);

public record SendMessageReq(string Id, string SenderId, string ReceiverId, string Content, bool Seen, DateTime? SeenAt, DateTime CreatedAt);