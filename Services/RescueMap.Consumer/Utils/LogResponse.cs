namespace Rescuemap.consumer.Utils;

public static class LogResponse
{
   public static void LoggerRes(this ILogger logger, HttpResponseMessage response)
   {
      if (response.IsSuccessStatusCode)
         logger.LogInformation("Notification sent successfully.");
      else
         logger.LogWarning("Failed. Status: {Status}", response.StatusCode);
   }

}