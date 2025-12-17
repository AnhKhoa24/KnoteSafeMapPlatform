namespace UserService.Utils;

public static class ConvertTime
{
   public static string ToDurationText(this long? milliseconds, bool showZero = false)
   {
      var ms = milliseconds ?? 0;

      if (ms < 0)
         return "0ms";

      var ts = TimeSpan.FromMilliseconds(ms);
      var parts = new List<string>();

      void Add(int value, string unit)
      {
         if (value > 0 || showZero)
            parts.Add($"{value}{unit}");
      }

      Add(ts.Hours, "h");
      Add(ts.Minutes, "m");
      Add(ts.Seconds, "s");
      Add(ts.Milliseconds, "ms");

      return string.Join(" ", parts);
   }

}