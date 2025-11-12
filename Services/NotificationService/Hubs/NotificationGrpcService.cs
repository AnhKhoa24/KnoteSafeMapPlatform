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

   public override async Task<NotificationResponse> SendNotification(
    NotificationRequest request, ServerCallContext context)
   {
      if (request.GroupCodes == null || !request.GroupCodes.Any())
      {
         return new NotificationResponse
         {
            Success = false,
            Message = "GroupCodes is required"
         };
      }

      await SaveMessageInDB(request);

      foreach (var group in request.GroupCodes)
      {
         await _hubContext.Clients.Group(group)
             .SendAsync("ReceiveNotification", request.Title, request.Content);

         Console.WriteLine($"[gRPC] Gửi tới group {group}");
      }

      return new NotificationResponse
      {
         Success = true,
         Message = "Notification sent to multiple groups"
      };
   }

   private async Task SaveMessageInDB(NotificationRequest request)
   {
      var users = await _context.UserNotiGroups
          .Where(u => request.GroupCodes.Contains(u.notificationGroup!.GroupCode))
          .ToListAsync();

      var userMessages = users.Select(u => new UserMessage
      {
         UserId = u.UserId,
         Title = request.Title,
         Content = request.Content
      }).ToList();

      _context.UserMessages.AddRange(userMessages);
      await _context.SaveChangesAsync();
   }

}
