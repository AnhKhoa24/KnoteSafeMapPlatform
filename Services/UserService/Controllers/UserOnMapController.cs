using Microsoft.AspNetCore.Mvc;
using UserService.Context;
using Microsoft.EntityFrameworkCore;
using UserService.Contracts;
using UserService.Models;
using UserService.Services;

namespace UserService.Controllers;

[ApiController]
[Route("[controller]")]
public class UserOnMapController : ControllerBase
{
   private readonly IKafkaProducerService _kafka;
   public UserOnMapController(IKafkaProducerService kafka)
   {
      _kafka = kafka;
   }
   [HttpPost("update")]
   public async Task<IActionResult> UpdateUserOnMap(UpdateUserOnMap req)
   {
      await _kafka.ProduceAsync(req);
      return Ok(req);
   }
   
}