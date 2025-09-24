using Service.Auth.Common.Behaviors;
using Service.Auth.Common.Interface;

namespace Service.Auth.Common;

public static class AddCommonDependencyInjection
{
   public static IServiceCollection AddCommon(this IServiceCollection services)
   {
      services.AddScoped<IAuthentication, Authentication>();
      return services;
   }
}