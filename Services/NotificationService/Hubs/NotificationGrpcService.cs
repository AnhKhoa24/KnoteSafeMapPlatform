using Grpc.Core;
using Microsoft.AspNetCore.SignalR;
using NotificationService.Hubs;
using NotificationService.Grpc;

public class NotificationGrpcService : NotificationGrpc.NotificationGrpcBase
{
    private readonly IHubContext<NotificationHub> _hubContext;

    public NotificationGrpcService(IHubContext<NotificationHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public override async Task<NotificationResponse> SendNotification(NotificationRequest request, ServerCallContext context)
    {
        if (string.IsNullOrWhiteSpace(request.GroupCode))
        {
            return new NotificationResponse
            {
                Success = false,
                Message = "GroupCode is required"
            };
        }

        await _hubContext.Clients.Group(request.GroupCode)
            .SendAsync("ReceiveNotification", request.Title, request.Content);

        Console.WriteLine($"[gRPC] Gửi tới group {request.GroupCode}");

        return new NotificationResponse
        {
            Success = true,
            Message = "Notification sent"
        };
    }
}
