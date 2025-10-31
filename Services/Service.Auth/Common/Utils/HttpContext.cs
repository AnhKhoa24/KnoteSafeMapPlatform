using System.Net;

namespace Service.Auth.Common.Utils;

public static class HttpContextExtensions
{
   public static string? GetClientIp(this HttpContext context)
   {
      if (context.Request.Headers.TryGetValue("X-Forwarded-For", out var ipHeader))
      {
         return ipHeader.ToString().Split(',').FirstOrDefault()?.Trim();
      }

      var ip = context.Connection.RemoteIpAddress;

      if (ip == null) return null;
      if (ip.IsIPv4MappedToIPv6) return ip.MapToIPv4().ToString();
      if (ip.Equals(IPAddress.IPv6Loopback)) return IPAddress.Loopback.ToString();

      return ip.ToString();
   }
}

