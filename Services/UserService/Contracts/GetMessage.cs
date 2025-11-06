namespace UserService.Contracts;

public record GetMessageRequest(string UserId);

public record GetMessageResponse(string Id, string? Title, string? Content, string? Icon, bool Seen, string CreatedAt);


public record DeleteAllMsgReq(string UserId);
public record DeleteMessageByIdReq(string MessageId);

