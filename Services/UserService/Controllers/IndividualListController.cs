namespace UserService.Controllers;

using Microsoft.AspNetCore.Mvc;
using UserService.Models;
using UserService.Services;

[ApiController]
[Route("[controller]")]
public class IndividualListController : ControllerBase
{
   private readonly IRescueRepository _service;

   public IndividualListController(IRescueRepository service)
   {
      _service = service;
   }

   [HttpGet]
   public async Task<IActionResult> IndividualListByUserId(Guid userId)
   {
      var userType = await _service.GetUserType(userId);
      return userType switch
      {
         TypeUser.unknown => Problem(title:"Not Found", statusCode: StatusCodes.Status404NotFound ),
         TypeUser.rescuer or TypeUser.rescuer_level1 or TypeUser.rescuer_level2 => Ok(await _service.GetRescue(userId)),
         TypeUser.victim => Ok(await _service.GetVictim(userId)),
         _ => Problem("Invalid type for user")
      };
   }
}