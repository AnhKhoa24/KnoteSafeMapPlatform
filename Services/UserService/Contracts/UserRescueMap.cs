namespace UserService.Contracts;

public record JoinNewUserOnMap(string userId, double latitude, double longitude, string typeUser);
public record UpdateStatus(string userId, string typeUser);
public record UpdateUserOnMap(string userId, double latitude, double longitude, string typeUser);