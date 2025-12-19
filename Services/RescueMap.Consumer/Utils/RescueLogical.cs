using Rescuemap.consumer.Models;

namespace Rescuemap.consumer.Utils;

public static class RescueLogical
{
   public static RescueStatus Transit(RescueStatus current, RescueEvent evt)
   {
      return (current, evt) switch
      {
         (RescueStatus.RequestedByVictim, RescueEvent.Accept) => RescueStatus.AcceptedByRescuer,
         (RescueStatus.RequestedByRescuer, RescueEvent.Accept) => RescueStatus.AcceptedByVictim,
         (RescueStatus.AcceptedByVictim, RescueEvent.Accept) => RescueStatus.EnRoute,
         (RescueStatus.AcceptedByRescuer, RescueEvent.Accept) => RescueStatus.EnRoute,
         (RescueStatus.EnRoute, RescueEvent.Accept) => RescueStatus.Arrived,
         (RescueStatus.Arrived, RescueEvent.Accept) => RescueStatus.Completed,
         // (RescueStatus.EnRoute, RescueEvent.Arrive) => RescueStatus.Arrived,
         // (RescueStatus.Arrived, RescueEvent.Complete) => RescueStatus.Completed,
         (var s, RescueEvent.Cancel)
               when s != RescueStatus.Completed && s != RescueStatus.Cancelled => RescueStatus.Cancelled,
         _ => RescueStatus.Unknown
      };
   }

   public static RescueStatus ToEnum(this string value)
   {
      if (string.IsNullOrWhiteSpace(value))
         return RescueStatus.Unknown;

      return Enum.TryParse<RescueStatus>(value, out var status)
         ? status
         : RescueStatus.Unknown;
   }
}