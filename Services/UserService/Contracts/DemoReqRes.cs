namespace UserService.Contracts;


public record DemoUserRequest(
   string FirstName,
   string LastName,
   string Email,
   string Password
);