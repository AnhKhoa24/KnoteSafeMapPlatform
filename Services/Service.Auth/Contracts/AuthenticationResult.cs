namespace Service.Auth.Contracts;

public record AuthenticationResult(
   string UserName,
   string FirstName,
   string LastName,
   string AccessToken, 
   string RefreshToken
);