namespace Rescuemap.consumer.Models;
public record UpdateUserOnMap(string userId, double latitude, double longitude, string typeUser, bool onStatus);