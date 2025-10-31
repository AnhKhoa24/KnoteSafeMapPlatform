namespace Service.Auth.Contracts;

public record RegisterRequest(
   string FirstName,
   string LastName,
   string Email,
   string Password
);


public record RegisterService(
   string FirstName,
   string LastName,
   string Email,
   string Password,
   string IpAddress
);