namespace NotificationService.Models;

public record NotificationMessage(List<GroupCode> groupCodes, string title, string content);

public record GroupCode(string group, List<string> members);