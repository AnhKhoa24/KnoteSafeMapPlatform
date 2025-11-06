using Microsoft.AspNetCore.Mvc;
using UserService.Common.Services;
using UserService.Context;
using UserService.Contracts;
using Microsoft.EntityFrameworkCore;
using UserService.Models;
using UserService.Common.Utils;

namespace UserService.Controllers;

[ApiController]
[Route("[controller]")]
public class LocationController : ControllerBase
{
   private readonly UserContext _context;
   private readonly GeoService _geoService;

   public LocationController(UserContext context, GeoService geoService)
   {
      _context = context;
      _geoService = geoService;
   }

   [HttpGet("check-health")]
   public IActionResult CheckLocationApi()
   {
      return Ok(new { health = "Good.", message = "[UserService]Location API is working." });
   }

   [HttpPost("user-locationup")]
   public async Task<IActionResult> UserLocationUp(UserLocationUpRequest request)
   {
      if (!Guid.TryParse(request.UserId, out Guid userId))
      {
         return Problem(detail: "Error in userId to Guid type.", title: "Data error.");
      }

      var result = await _geoService.GetDistrictAsync(request.Latitude, request.Longitude);
      if (result == null)
      {
         return Problem(detail: "The district cannot be determined from the given coordinates.", title: "Geographic lookup error.");
      }

      var existing = await _context.UserLocations
            .Where(x => x.UserId == userId && x.MaQuan == result.MaQuan)
            .ToListAsync();

      await AssignGroup(userId, result);

      var isAddRecord = false;
      if (!existing.Any()) isAddRecord = true;
      else
      {
         isAddRecord = !existing.Any(x =>
               GeoUtils.CalculateDistanceKm(request.Latitude, request.Longitude, x.Latitude, x.Longitude) <= 5);
      }
      if (isAddRecord)
      {
         var newUserLocation = new UserLocation
         {
            MaQuan = result.MaQuan,
            TenQuan = result.TenQuan,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            UserId = userId
         };
         await _context.UserLocations.AddAsync(newUserLocation);

         await _context.SaveChangesAsync();
         return Ok(newUserLocation);
      }
      return Problem(detail: "Position already exists.", title: $"Location unchanged. User {userId} is still at {result.TenQuan}.");
   }

   private IActionResult Problem(string detail, string title)
   {
      return Problem(
            detail: detail,
            title: title,
            statusCode: StatusCodes.Status400BadRequest,
            instance: HttpContext.Request.Path
        );
   }

   private async Task AssignGroup(Guid userId, DistrictResponse result)
   {
      var groupId = await _context.NotificationGroups.FirstOrDefaultAsync(x => x.GroupCode == result.MaQuan);
      if (groupId is not null)
      {
         var userNoti = await _context.UserNotiGroups.FirstOrDefaultAsync(x => x.UserId == userId);
         if (userNoti is not null)
         {
            userNoti.GroupID = groupId.Id;
         }
         else
         {
            var newUserNoti = new UserNotiGroup
            {
               GroupID = groupId.Id,
               UserId = userId,
            };
            await _context.UserNotiGroups.AddAsync(newUserNoti);
         }
         await _context.SaveChangesAsync();
      }
   }
}