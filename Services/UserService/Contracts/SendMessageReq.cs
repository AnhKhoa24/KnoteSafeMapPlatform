namespace UserService.Contracts;

public record SendMessageReq(string senderId, string receiverId, string content);