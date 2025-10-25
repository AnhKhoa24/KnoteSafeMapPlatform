namespace Service.Auth.Contracts;

public record AuthenticationResult(
   string Id,
   string UserName,
   string FirstName,
   string LastName,
   string AccessToken,
   string RefreshToken
);

public record AuthenticationGGResult(
   string Id,
   string UserName,
   string FirstName,
   string LastName,
   string Picture,
   string AccessToken,
   string RefreshToken
);