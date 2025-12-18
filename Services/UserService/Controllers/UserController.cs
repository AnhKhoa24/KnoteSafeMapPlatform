using Microsoft.AspNetCore.Mvc;
using UserService.Context;
using Microsoft.EntityFrameworkCore;
using UserService.Utils;
using UserService.Models;
using UserService.Contracts;

namespace UserService.Controllers;

[ApiController]
[Route("[controller]")]
public class UserController : ControllerBase
{
   private readonly UserContext _context;

   public UserController(UserContext context)
   {
      _context = context;
   }
   [HttpGet]
   public async Task<IActionResult> GetInfor(Guid Id)
   {
      var user = await _context.Users.FirstOrDefaultAsync(f => f.Id == Id);
      if (user is null) return Problem(detail: "Tài khoản không tồn tại", statusCode: StatusCodes.Status404NotFound);

      var rescue = await _context.RecueUserOnMaps.FirstOrDefaultAsync(f => f.UserId == Id);
      var connection = await _context.UserConnections.FirstOrDefaultAsync(f => f.UserId == Id
         && f.Type == TypeConnection.Notification.ToString());

      return Ok(new UserInformation(
         user.Id,
         user.FirstName,
         user.LastName,
         user.Username,
         user.Email,
         user.Phone,
         user.Provider,
         user.Picture,
         connection?.duration.ToDurationText(),
         user.CreatedAt,
         rescue is null ? null : new RescueOffUserInfor(
            rescue.Latitude,
            rescue.Longitude,
            rescue.TypeUser,
            rescue.OnStatus,
            rescue.OnlineAt,
            rescue.OfflineAt,
            rescue.CreatedAt
         )
      ));
   }

   [HttpPost]
   public async Task<IActionResult> RegisterRescuer(UserInformation request)
   {
      if (request is { FirstName: null }
         || request is { LastName: null }
         || request is { Email: null }
         || request is { Phone: null })
      {
         return Problem("Thiếu thông tin", statusCode: StatusCodes.Status400BadRequest);
      }

      var user = await _context.Users.FirstOrDefaultAsync(s => s.Id == request.Id);
      if (user is null) return Problem(detail: "Tài khoản không tồn tại", statusCode: StatusCodes.Status404NotFound);

      user.LastName = request!.LastName!;
      user.FirstName = request!.FirstName!;
      user.Email = request.Email;
      user.Phone = request.Phone;

      if (request.rescueMap is not null)
      {
         var userOnRescue = await _context.RecueUserOnMaps.FirstOrDefaultAsync(s => s.UserId == request.Id);
         if (userOnRescue is not null)
         {
            userOnRescue.TypeUser = request.rescueMap.TypeUser;
            userOnRescue.OnStatus = request.rescueMap.OnStatus;
         }
      }
      await _context.SaveChangesAsync();

      return Ok(new UserInformation(
         user.Id,
         user.FirstName,
         user.LastName,
         user.Username,
         user.Email,
         user.Phone,
         user.Provider,
         user.Picture,
         request.duration,
         user.CreatedAt,
         request.rescueMap
      ));
   }
}