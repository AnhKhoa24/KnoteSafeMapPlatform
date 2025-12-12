using Microsoft.AspNetCore.Mvc;
using UserService.Context;
using Microsoft.EntityFrameworkCore;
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

   [HttpGet("recentRescue")]
   public async Task<IActionResult> RecentRescue(Guid userId, double radius, string type)
   {
      var selected = await _context.RecueUserOnMaps
      .FirstAsync(x => x.UserId == userId);
      var result = await _context.RecueUserOnMaps
         .FromSqlInterpolated($@"
    WITH cte AS (
        SELECT r.*,
            (6371 * acos(
                LEAST(1, GREATEST(-1,
                    cos(radians({selected.Latitude}))
                    * cos(radians(r.""Latitude""))
                    * cos(radians(r.""Longitude"") - radians({selected.Longitude}))
                    + sin(radians({selected.Latitude})) * sin(radians(r.""Latitude""))
                ))
            )) AS distance
        FROM ""RecueUserOnMaps"" r
        WHERE r.""UserId"" != {userId} AND r.""TypeUser"" = {type}
    )
    SELECT *
    FROM cte
    WHERE distance <= {radius}
    ORDER BY distance;
")
       .ToListAsync();

      var userIds = result.Select(x => x.UserId).ToList();
      var users = await _context.Users
          .Where(u => userIds.Contains(u.Id))
          .ToListAsync();

      var resultDto = result
          .Select(item =>
          {
             var (value, unit) = Distance.Distance2Point(
           selected.Latitude,
           selected.Longitude,
           item.Latitude,
           item.Longitude
       );

             var user = users.FirstOrDefault(u => u.Id == item.UserId);

             return new
             {
                // RecueUserOnMaps fields
                item.Id,
                item.UserId,
                item.Latitude,
                item.Longitude,
                item.IsOnline,
                item.TypeUser,
                item.Verified,
                item.ConnectionId,
                item.OnlineAt,
                item.OfflineAt,
                item.CreatedAt,

                // Distance fields
                Distance = value,
                DistanceUnit = unit,

                // Flatten user info (không wrapper User = {...})
                FirstName = user?.FirstName,
                LastName = user?.LastName,
                Username = user?.Username,
                Email = user?.Email,
                Phone = user?.Phone,
                Picture = user?.Picture
             };
          })
          .ToList();

      return Ok(resultDto);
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