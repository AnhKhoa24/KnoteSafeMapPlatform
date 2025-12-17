using UserService.Models;

namespace UserService.Utils;

public static class ConvertStringToEnum
{
   public static TypeUser ToTypeUser(this string? value)
   {
      if (string.IsNullOrWhiteSpace(value))
         return TypeUser.unknown;

      return Enum.TryParse<TypeUser>(value, true, out var result)
          ? result
          : TypeUser.unknown;
   }
}