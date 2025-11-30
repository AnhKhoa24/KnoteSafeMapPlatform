namespace UserService.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserService.Context;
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
   public async Task<IActionResult> IndividualListByUserId(Guid userId, string type = "all")
   {
      type = type.Trim().ToLowerInvariant();

      return type switch
      {
         "all" => Ok(await _service.GetAll(userId)),
         "rescue" => Ok(await _service.GetRescue(userId)),
         "victim" => Ok(await _service.GetVictim(userId)),
         _ => Problem("Invalid type")
      };
   }
}