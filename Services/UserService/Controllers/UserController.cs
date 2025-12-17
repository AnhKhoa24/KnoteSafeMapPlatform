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
      var connection = await _context.UserConnections.FirstOrDefaultAsync(f=>f.UserId == Id 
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
         rescue is null? null: new RescueOffUserInfor(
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


   // [HttpPost]
   // public async Task<IActionResult> RegisterRescuer()
   // {
      
   // }
}