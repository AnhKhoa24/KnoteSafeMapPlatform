using Microsoft.EntityFrameworkCore;

namespace Service.Auth.Context;


public static class AddDbContextDependencyInjection
{
   public static IServiceCollection AddAuthDbContext(this IServiceCollection services, IConfiguration configuration)
   {
      services
         .AddDbContext<AuthDbContext>(options
                  => options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
      return services;
   }
}