using Grpc.Core;
using Microsoft.AspNetCore.SignalR;
using NotificationService.Hubs;
using NotificationService.Grpc;
using NotificationService.Context;
using NotificationService.Models;
using Microsoft.EntityFrameworkCore;

public class NotificationGrpcService : NotificationGrpc.NotificationGrpcBase
{
   private readonly IHubContext<NotificationHub> _hubContext;
   private readonly NotificationContext _context;
   public NotificationGrpcService(IHubContext<NotificationHub> hubContext, NotificationContext context)
   {
      _hubContext = hubContext;
      _context = context;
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
      await SaveMessgeInDB(request);

      await _hubContext.Clients.Group(request.GroupCode)
          .SendAsync("ReceiveNotification", request.Title, request.Content);

      Console.WriteLine($"[gRPC] Gửi tới group {request.GroupCode}");

      return new NotificationResponse
      {
         Success = true,
         Message = "Notification sent"
      };
   }

   private async Task SaveMessgeInDB(NotificationRequest message)
   {
      var users = await _context.UserNotiGroups.Where(s => s.notificationGroup!.GroupCode == message.GroupCode).ToListAsync();

      var userMessages = users.Select(u => new UserMessage
      {
         UserId = u.UserId,
         Title = message.Title,
         Content = message.Content
      }).ToList();

      _context.UserMessages.AddRange(userMessages);
      await _context.SaveChangesAsync();
   }
}
