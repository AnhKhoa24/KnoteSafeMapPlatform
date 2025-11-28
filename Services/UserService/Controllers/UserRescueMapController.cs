using Microsoft.AspNetCore.Mvc;
using UserService.Context;
using Microsoft.EntityFrameworkCore;
using UserService.Contracts;
using UserService.Models;
using UserService.Services;

namespace UserService.Controllers;

[ApiController]
[Route("[controller]")]
public class UserRescueMapController : ControllerBase
{
   private readonly UserContext _context;
   private readonly IKafkaProducerService _kafka;
   public UserRescueMapController(UserContext context, IKafkaProducerService kafka)
   {
      _context = context;
      _kafka = kafka;
   }
   [HttpGet]
   public async Task<IActionResult> GetUserOnMap(Guid userId)
   {
      var usersOnMap = await _context.RecueUserOnMaps.Where(s => s.IsOnline == true && s.UserId != userId).ToListAsync();
      return Ok(usersOnMap);
   }
   [HttpPost]
   public async Task<IActionResult> JoinNewUserOnMap(JoinNewUserOnMap req)
   {
      Guid.TryParseExact(req.userId, "D", out Guid userId);
      var userOnMap = await _context.RecueUserOnMaps.FirstOrDefaultAsync(f => f.UserId == userId);
      if (userOnMap is not null)
      {
         userOnMap.IsOnline = true;
         userOnMap.Latitude = req.latitude;
         userOnMap.Longitude = req.longitude;
         userOnMap.OnlineAt = DateTime.UtcNow;
         userOnMap.ConnectionId = req.connectionId;
         await _context.SaveChangesAsync();
         return Ok(userOnMap);
      }
      else
      {
         var newUserOnMap = new RecueUserOnMap
         {
            UserId = userId,
            Latitude = req.latitude,
            Longitude = req.longitude,
            TypeUser = req.typeUser,
            OnlineAt = DateTime.UtcNow,
            IsOnline = true,
            ConnectionId = req.connectionId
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
   // [HttpPost("test")]
   // public async Task<IActionResult> SendMessage()
   // {
   //    var data = new UpdateStatus(Guid.NewGuid().ToString(), "need_help");

   //    await _kafka.ProduceAsync(data);

   //    return Ok("Sent!");
   // }
}