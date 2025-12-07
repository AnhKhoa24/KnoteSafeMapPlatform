namespace Rescuemap.consumer.Models;
public record RescueRequest(string RescueUserId, string VictimUserId, double DistanceValue, string DistanceUnit,
   string Route);

public record UpdateStatusRescue(string rescueId, string? status, bool? confirm);