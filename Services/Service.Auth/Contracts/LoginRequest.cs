namespace Service.Auth.Contracts;

public record LoginRequest(
   string Username,
   string Password
);

public record LoginService(
   string Username,
   string Password,
   string IpAddress
);