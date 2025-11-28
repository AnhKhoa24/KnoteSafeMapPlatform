using Microsoft.AspNetCore.Mvc;
using MapService.Services;
using MapService.Models;
using NetTopologySuite.Geometries;
using MapService.Utils;


namespace MapService.Controllers
{
   [ApiController]
   [Route("[controller]")]
   public class TrafficCamsController : ControllerBase
   {
      private readonly TrafficCamService _trafficCamService;

      public TrafficCamsController(TrafficCamService trafficCamService)
      {
         _trafficCamService = trafficCamService;
      }

      [HttpGet("getall")]
      public async Task<ActionResult> GetAll()
      {
         var cams = await _trafficCamService.GetAllAsync();
         return Ok(cams);
      }

      [HttpGet("{id:length(24)}")]
      public async Task<ActionResult<TrafficCam>> GetById(string id)
      {
         var cam = await _trafficCamService.GetByIdAsync(id);
         if (cam == null)
            return NotFound();
         return Ok(cam);
      }

      [HttpPost("cameras")]
      public async Task<IActionResult> GetCamerasOnRoute(RouteQuery request)
      {
         var routePoints = PolylineHelper.Decode(request.polyline);
         var cams = await _trafficCamService.GetCamerasAlongRouteAsync(routePoints, request.maxDistanceMeters);
         return Ok(new
         {
            total = cams.Count,
            cameras = cams
         });
      }

   }
}
