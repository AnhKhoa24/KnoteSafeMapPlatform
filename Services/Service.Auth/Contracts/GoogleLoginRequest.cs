namespace Service.Auth.Contracts;


public record GoogleLoginRequest(string GoogleToken);
public record RefreshRequest(string RefreshToken, string IpAddress);