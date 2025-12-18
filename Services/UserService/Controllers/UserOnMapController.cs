using Microsoft.AspNetCore.Mvc;
using UserService.Context;
using Microsoft.EntityFrameworkCore;
using UserService.Contracts;
using UserService.Models;
using UserService.Services;
using Microsoft.Extensions.Options;

namespace UserService.Controllers;

[ApiController]
[Route("[controller]")]
public class UserOnMapController : ControllerBase
{
   private readonly IKafkaProducerService _kafka;
   private readonly KafkaSettings _settings;
   public UserOnMapController(IKafkaProducerService kafka, IOptions<KafkaSettings> options)
   {
      _kafka = kafka;
      _settings = options.Value;
   }
   [HttpPost("update")]
   public async Task<IActionResult> UpdateUserOnMap(UpdateUserOnMap req)
   {
      await _kafka.ProduceAsync(req, _settings.Topic.RescueMap);
      return Ok(req);
   }
   [HttpPost("addRescue")]
   public async Task<IActionResult> AddRescue(RescueRequest req)
   {
      await _kafka.ProduceAsync(req, _settings.Topic.AddRescue);
      return Ok(req);
   }

   [HttpPost("updateStatus")]
   public async Task<IActionResult> UpdateStatus(UpdateStatusRescue req)
   {
      await _kafka.ProduceAsync(req, _settings.Topic.UpdateRescue);
      return Ok(req);
   }

   [HttpPost("updateLocation")]
   public async Task<IActionResult> UpdateLocation(UserLocationUpRequest req)
   {
      await _kafka.ProduceAsync(req, _settings.Topic.Location);
      return Ok(req);
   }

   [HttpPost("userOffline")]
   public async Task<IActionResult> Offline(OfflineUserReq req)
   {
      await _kafka.ProduceAsync(req, _settings.Topic.OfflineEvent);
      return Ok(req);
   }
}