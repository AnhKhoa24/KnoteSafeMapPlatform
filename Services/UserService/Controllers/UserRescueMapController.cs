using Microsoft.AspNetCore.Mvc;
using UserService.Context;
using Microsoft.EntityFrameworkCore;
using UserService.Contracts;
using UserService.Models;
using UserService.Utils;

namespace UserService.Controllers;

[ApiController]
[Route("[controller]")]
public class UserRescueMapController : ControllerBase
{
   private readonly UserContext _context;
   public UserRescueMapController(UserContext context)
   {
      _context = context;
   }
   [HttpGet]
   public async Task<IActionResult> GetUserOnMap(Guid userId)
   {
      var usersOnMap = await _context.RecueUserOnMaps
         .Where(s => s.IsOnline == true && s.UserId != userId && s.OnStatus == true)
         .ToListAsync();
      return Ok(usersOnMap);
   }
   [HttpPost]
   public async Task<IActionResult> JoinNewUserOnMap(JoinNewUserOnMap req)
   {
      if (req is { latitude: not null, longitude: not null } &&
      req is not { latitude: >= -90 and <= 90, longitude: >= -180 and <= 180 })
      {
         return Problem("Invalid coordinate");
      }
      var userOnMap = await _context.RecueUserOnMaps.FirstOrDefaultAsync(f => f.UserId == req.userId.ToGuid());
      if (userOnMap is not null)
      {
         userOnMap.IsOnline = true;
         userOnMap.Latitude = req.latitude ?? userOnMap.Latitude;
         userOnMap.Longitude = req.longitude ?? userOnMap.Longitude;
         userOnMap.OnlineAt = DateTime.UtcNow;
         await _context.SaveChangesAsync();
         return Ok(userOnMap);
      }
      else
      {
         if (req is not { latitude: not null, longitude: not null })
         {
            return Problem(
                detail: "New user must provide latitude and longitude",
                statusCode: StatusCodes.Status409Conflict
            );
         }
         var newUserOnMap = new RecueUserOnMap
         {
            UserId = req.userId.ToGuid(),
            Latitude = (double)req.latitude,
            Longitude = (double)req.longitude,
            TypeUser = TypeUser.victim.ToString(),
            OnlineAt = DateTime.UtcNow,
            IsOnline = true
         };
         await _context.RecueUserOnMaps.AddAsync(newUserOnMap);
         await _context.SaveChangesAsync();
         return Ok(newUserOnMap);
      }
   }
   [HttpPut]
   public async Task<IActionResult> UpdateStatus(UpdateStatus req)
   {
      Guid.TryParseExact(req.userId, "D", out Guid userId);
      var userOnMap = await _context.RecueUserOnMaps.FirstOrDefaultAsync(f => f.UserId == userId);
      if (userOnMap is not null)
      {
         userOnMap.IsOnline = true;
         userOnMap.TypeUser = req.typeUser;
         await _context.SaveChangesAsync();
         return Ok(userOnMap);
      }
      else
      {
         return Problem(detail: "Không tìm thấy dữ liệu", statusCode: StatusCodes.Status404NotFound);
      }
   }
}