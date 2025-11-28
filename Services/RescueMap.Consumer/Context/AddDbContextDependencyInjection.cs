using Microsoft.EntityFrameworkCore;

namespace Rescuemap.consumer.Context;

public static class AddDbContextDependencyInjection
{
   public static IServiceCollection AddRescueContext(this IServiceCollection services, IConfiguration configuration)
   {
      services
         .AddDbContext<RescueContext>(options
                  => options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
      return services;
   }
}