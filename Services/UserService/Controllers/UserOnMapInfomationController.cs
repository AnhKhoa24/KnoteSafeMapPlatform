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
public class UserOnMapInfomationController : ControllerBase
{
   private readonly UserContext _context;

   public UserOnMapInfomationController(UserContext context)
   {
      _context = context;
   }
   [HttpGet]
   public async Task<IActionResult> GetInfor(Guid userTargetId, Guid userId)
   {
      var rescueUserOnMapTarget = await _context.RecueUserOnMaps.FirstOrDefaultAsync(c => c.UserId == userTargetId);
      var rescueUserOnMapFrom = await _context.RecueUserOnMaps.FirstOrDefaultAsync(c => c.UserId == userId);
      var userInfor = await _context.Users.FirstOrDefaultAsync(c => c.Id == userTargetId);
      if (rescueUserOnMapTarget is null || rescueUserOnMapFrom is null || userInfor is null)
      {
         return Problem(detail: "Không tìm thấy dữ liệu", statusCode: StatusCodes.Status404NotFound);
      }
      var rescue = await _context.Rescues
          .Where(s => s.VictimUserId == userTargetId)
          .OrderByDescending(s => s.CreatedAt)
          .FirstOrDefaultAsync();
          
      var (value, unit) = Distance.Distance2Point(rescueUserOnMapTarget!.Latitude, rescueUserOnMapTarget.Longitude
      , rescueUserOnMapFrom!.Latitude, rescueUserOnMapFrom.Longitude);
      return Ok(new
      {
         userTargetId,
         latitude = rescueUserOnMapTarget.Latitude,
         longitude = rescueUserOnMapTarget.Longitude,
         rescueUserOnMapTarget.TypeUser,
         distance = new
         {
            value,
            unit
         },
         userInfor.Picture,
         userInfor.Email,
         userInfor.LastName,
         userInfor.FirstName,
         userInfor.Username,
         userInfor.Phone,
         rescue
      });
   }
}