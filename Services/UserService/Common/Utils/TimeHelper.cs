using System.Runtime.InteropServices;

namespace UserService.Common.Utils;

public static class TimeHelper
{
   private static readonly TimeZoneInfo VietnamTimeZone =
        RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
            ? TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time")
            : TimeZoneInfo.FindSystemTimeZoneById("Asia/Ho_Chi_Minh");

   public static string ToHCMString(this DateTime dateTime)
   {
      if (dateTime.Kind != DateTimeKind.Utc)
         dateTime = dateTime.ToUniversalTime();

      var localTime = TimeZoneInfo.ConvertTimeFromUtc(dateTime, VietnamTimeZone);
      return localTime.ToString("HH:mm dd/MM/yyyy");
   }
}
