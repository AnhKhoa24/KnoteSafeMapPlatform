using Microsoft.EntityFrameworkCore;
using UserService.Context;

namespace Service.Auth.Context;

public static class AddDbContextDependencyInjection
{
   public static IServiceCollection AddUserContext(this IServiceCollection services, IConfiguration configuration)
   {
      services
         .AddDbContext<UserContext>(options
                  => options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
      return services;
   }
}