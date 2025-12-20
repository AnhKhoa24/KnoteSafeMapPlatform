using Microsoft.AspNetCore.Mvc;
using UserService.Context;
using Microsoft.EntityFrameworkCore;
using UserService.Utils;
using UserService.Models;
using UserService.Contracts;

namespace UserService.Controllers;

[ApiController]
[Route("[controller]")]
public class DemoController : ControllerBase
{
   private readonly UserContext _context;

   public DemoController(UserContext context)
   {
      _context = context;
   }
   [HttpGet]
   public async Task<IActionResult> GetUser()
   {
      var result = await _context.Users
            .Where(c => c.IsTest == true)
            .ToListAsync();
      return Ok(result);
   }
   [HttpGet("OnRescueMap")]
   public async Task<IActionResult> GetUserOnRescueMap()
   {
      var result = await _context.RecueUserOnMaps
         .Include(i => i.User)
         .Where(w => w.User.IsTest == true)
         .Select(s => new
         {
            s.UserId,
            s.Latitude,
            s.Longitude,
            s.TypeUser
         })
         .ToListAsync();
      return Ok(result);
   }
   [HttpPost]
   public async Task<IActionResult> InsertUser(DemoUserRequest request)
   {
      if (await _context.Users.FirstOrDefaultAsync(f => f.Email == request.Email) is not null)
      {
         return Problem();
      }

      var user = new User
      {
         FirstName = request.FirstName,
         LastName = request.LastName,
         Username = request.Email.Split('@')[0],
         Email = request.Email,
         PasswordHash = request.Password,
         Roles = new() { "USER" },
         IsTest = true
      };
      _context.Users.Add(user);
      await _context.SaveChangesAsync();
      return Ok(user);
   }

   [HttpPost("joinMap")]
   public async Task<IActionResult> JoinNewUserOnMap(JoinNewUserOnMap req)
   {
      if (req is { latitude: not null, longitude: not null } &&
      req is not { latitude: >= -90 and <= 90, longitude: >= -180 and <= 180 })
      {
         return Problem("Invalid coordinate");
      }

      var types = new List<string> { "victim", "rescuer" };
      var random = new Random();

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
            TypeUser = types[random.Next(types.Count)],
            OnlineAt = DateTime.UtcNow,
            IsOnline = true
         };
         await _context.RecueUserOnMaps.AddAsync(newUserOnMap);
         await _context.SaveChangesAsync();
         return Ok(newUserOnMap);
      }
   }
}