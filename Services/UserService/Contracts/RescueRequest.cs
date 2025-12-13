namespace UserService.Contracts;

public record RescueRequest(string FromUserId, string ToUserId, string? Route);

public record UpdateStatusRescue(string RescueId, bool IsNext, string? CancelReason);