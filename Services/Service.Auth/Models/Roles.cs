namespace Service.Auth.Models;
public static partial class Role
{
   public static class Admin
   {
      public static readonly List<string> Roles = new() { "ADMIN" };
   }

   public static class User
   {
      public static readonly List<string> Roles = new() { "USER" };
   }
}
