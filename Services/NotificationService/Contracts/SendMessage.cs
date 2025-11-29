using System.Runtime.CompilerServices;

namespace NotificationService.Contracts;

public record SendMessage(List<string> userIds, string typeConnection, string eventName, object message);