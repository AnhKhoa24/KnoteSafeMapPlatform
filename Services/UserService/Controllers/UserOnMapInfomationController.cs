using Microsoft.AspNetCore.Mvc;
using UserService.Context;
using Microsoft.EntityFrameworkCore;
using UserService.Utils;
using UserService.Services;

namespace UserService.Controllers;

[ApiController]
[Route("[controller]")]
public class UserOnMapInfomationController : ControllerBase
{
   private readonly UserContext _context;
   private readonly IRescueRepository _repo;

   public UserOnMapInfomationController(UserContext context, IRescueRepository repo)
   {
      _context = context;
      _repo = repo;
   }

   [HttpGet("recentRescue")]
   public async Task<IActionResult> RecentRescue(Guid userId, double radius, string type, int page = 1, int pageSize = 20)
   {
      var result = await _repo.GetRecentUser(userId, radius, type, page, pageSize);
      return Ok(result);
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