namespace Service.Auth.Contracts;


public record GoogleLoginRequest(string IdToken, string IpAddress);
public record RefreshRequest(string RefreshToken, string IpAddress);