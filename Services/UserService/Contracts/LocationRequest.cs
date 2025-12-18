namespace UserService.Contracts;

public record UserLocationUpRequest(string UserId, double Latitude, double Longitude);
