using UserService.Utils;

namespace UserService.Contracts;

public record RescueRequest(string RescueUserId, string VictimUserId, double DistanceValue, string DistanceUnit, string Route);

