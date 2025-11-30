using Microsoft.AspNetCore.Mvc;

namespace UserService.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserService.Context;

[ApiController]
[Route("[controller]")]
public class InboxMessageController : ControllerBase
{
   private readonly UserContext _context;

   public InboxMessageController(UserContext context)
   {
      _context = context;
   }
   [HttpGet]
   public async Task<IActionResult> Message(Guid senderId, Guid receiverId)
   {
      var messages = await _context.InboxMessages
          .Where(s =>
              (s.SenderId == senderId && s.ReceiverId == receiverId) ||
              (s.SenderId == receiverId && s.ReceiverId == senderId))
          .OrderBy(s => s.CreatedAt)
          .ToListAsync();
      return Ok(messages);
   }
}