using Microsoft.AspNetCore.Mvc;
using UserService.Context;
using Microsoft.EntityFrameworkCore;
using UserService.Contracts;
using UserService.Models;
using UserService.Services;
using UserService.Utils;

namespace UserService.Controllers;

[ApiController]
[Route("[controller]")]
public class RescueController : ControllerBase
{
   private readonly UserContext _context;
   public RescueController(UserContext context)
   {
      _context = context;
   }
   [HttpGet]
   public async Task<IActionResult> GetRescue(Guid userId)
   {
      var rescue = await _context.Rescues
          .Where(s => s.VictimUserId == userId)
          .OrderByDescending(s => s.CreatedAt)
          .FirstOrDefaultAsync();

      return Ok();
   }
   // [HttpGet] 
   // public async Task<IActionResult> GetRescueById(Guid rescueId)
   // {

   //    return Ok();
   // }

   [HttpPost]
   public async Task<IActionResult> AddRescue(RescueRequest req)
   {
      var rescueUser = await _context.Users.FirstOrDefaultAsync(s => s.Id == req.RescueUserId.ToGuid());
      var victimUser = await _context.Users.FirstOrDefaultAsync(s => s.Id == req.VictimUserId.ToGuid());

      if (rescueUser is null || victimUser is null)
      {
         return Problem(detail: "Không tìm thấy dữ liệu", statusCode: StatusCodes.Status404NotFound);
      }
      var newRescue = new Rescue
      {
         RescueUserId = rescueUser.Id,
         RescueUserName = $"{rescueUser.LastName} {rescueUser.FirstName}",
         RescueUserPhone = rescueUser.Phone,
         RescueUserMail = rescueUser.Email,
         VictimUserId = victimUser.Id,
         VictimUserName = $"{victimUser.LastName} {victimUser.FirstName}",
         VictimUserPhone = victimUser.Phone,
         VictimUserMail = victimUser.Email,
         Status = RescueStatus.Pending,
         DistanceValue = req.DistanceValue,
         DistanceUnit = req.DistanceUnit,
         Route = req.Route
      };

      await _context.Rescues.AddAsync(newRescue);
      await _context.SaveChangesAsync();
      return Ok(newRescue);
   }
}