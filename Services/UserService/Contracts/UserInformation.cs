namespace UserService.Contracts;

public record UserInformation(
   Guid Id,
   string? FirstName,
   string? LastName,
   string Username,
   string? Email,
   string? Phone,
   string? Provider,
   string? Picture,
   string? duration,
   DateTime CreatedAt,
   RescueOffUserInfor? rescueMap
);

public record RescueOffUserInfor(
   double? Latitude,
   double? Longitude,
   string? TypeUser,
   bool? OnStatus,
   DateTime? OnlineAt,
   DateTime? OfflineAt,
   DateTime? OfflCreated
);