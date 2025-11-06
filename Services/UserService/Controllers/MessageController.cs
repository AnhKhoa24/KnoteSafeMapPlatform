using Microsoft.EntityFrameworkCore;
using UserService.Models;
using UserService.Common.Utils;
using Microsoft.AspNetCore.Mvc;
using UserService.Context;
using UserService.Contracts;

namespace UserService.Controllers;

[ApiController]
[Route("[controller]")]
public class MessageController : ControllerBase
{
   private readonly UserContext _context;

   public MessageController(UserContext context)
   {
      _context = context;
   }

   [HttpGet]
   public async Task<IActionResult> GetMessage([FromQuery] Guid userId)
   {
      var msgs = await _context.UserMessages
         .Where(s => s.UserId == userId)
         .OrderBy(s => s.Seen)                  
         .ThenByDescending(s => s.CreatedAt)    
         .ToListAsync();


      var result = msgs.Select(r => new GetMessageResponse(
          r.Id.ToString(),
          r.Title,
          r.Content,
          r.Icon,
          r.Seen,
          r.CreatedAt.ToHCMString()
      )).ToList();

      return Ok(result);
   }

   [HttpPut]
   public async Task<IActionResult> SeenMessage([FromQuery] Guid msgId)
   {
      var message = await _context.UserMessages.FirstOrDefaultAsync(s => s.Id == msgId);
      if (message != null)
      {
         message.Seen = true;
         await _context.SaveChangesAsync();
      }
      return Ok();
   }

   [HttpDelete("by-id")]
   public async Task<IActionResult> DeleteMessage([FromQuery] Guid msgId)
   {
      var message = await _context.UserMessages.FirstOrDefaultAsync(s => s.Id == msgId);
      if (message != null)
      {
         _context.UserMessages.Remove(message);
         await _context.SaveChangesAsync();
      }
      return Ok();
   }
   [HttpDelete("all")]
   public async Task<IActionResult> DeleteAllMessages([FromQuery] Guid userId)
   {
      var msgs = await _context.UserMessages
                  .Where(s => s.UserId == userId)
                  .ToListAsync();
      _context.UserMessages.RemoveRange(msgs);
      await _context.SaveChangesAsync();
      return Ok(new { message = "All messages deleted successfully." });
   }
}