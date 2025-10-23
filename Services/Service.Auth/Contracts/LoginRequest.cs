namespace Service.Auth.Contracts;

public record LoginRequest(
   string Username,
   string Password,
   string IpAddress
);
