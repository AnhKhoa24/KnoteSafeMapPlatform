using Microsoft.AspNetCore.Mvc;

namespace UserService.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using UserService.Context;
using UserService.Contracts;
using UserService.Models;
using UserService.Services;
using UserService.Utils;

[ApiController]
[Route("[controller]")]
public class InboxMessageController : ControllerBase
{
   private readonly UserContext _context;
   private readonly IKafkaProducerService _kafka;
   private readonly KafkaSettings _settings;

   public InboxMessageController(UserContext context, IKafkaProducerService kafka, IOptions<KafkaSettings> options)
   {
      _context = context;
      _kafka = kafka;
      _settings = options.Value;
   }
   [HttpGet]
   public async Task<IActionResult> Message(Guid senderId, Guid receiverId)
   {
      var messages = await _context.InboxMessages
          .Where(s =>
              (s.SenderId == senderId && s.ReceiverId == receiverId) ||
              (s.SenderId == receiverId && s.ReceiverId == senderId))
          .OrderByDescending(s => s.CreatedAt)
          .ToListAsync();
      return Ok(messages);
   }
   [HttpPost]
   public async Task<IActionResult> SendMessage(SendMessageReq req)
   {
      var message = new InboxMessage
      {
         SenderId = req.senderId.ToGuid(),
         ReceiverId = req.receiverId.ToGuid(),
         Content = req.content,
      };
      await _kafka.ProduceAsync(message, _settings.Topic.InboxMessage);
      return Ok(message);
   }
}