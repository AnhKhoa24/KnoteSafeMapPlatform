namespace Rescuemap.consumer.Models;
public record RescueRequest(string FromUserId, string ToUserId, string? Route);

public record UpdateStatusRescue(string RescueId, bool IsNext, string? CancelReason);

public record SendMessageReq(string Id, string SenderId, string ReceiverId, string Content, bool Seen, DateTime? SeenAt, DateTime CreatedAt);


public record UpdateLocation(string UserId, double Latitude, double Longitude);