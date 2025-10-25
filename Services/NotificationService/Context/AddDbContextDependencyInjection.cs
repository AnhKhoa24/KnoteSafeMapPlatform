using Microsoft.EntityFrameworkCore;

namespace NotificationService.Context;

public static class AddDbContextDependencyInjection
{
   public static IServiceCollection AddNotiDbContext(this IServiceCollection services, IConfiguration configuration)
   {
      services
         .AddDbContext<NotificationContext>(options
                  => options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
      return services;
   }
}