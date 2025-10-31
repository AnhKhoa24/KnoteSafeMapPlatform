
namespace Gateway.Dependency;

public static partial class AddServicesDependencyInjection
{
   public static IWebHostBuilder AddPortGateway(this IWebHostBuilder builder, IConfiguration configuration)
   {
      var port = configuration.GetValue<int>("Port");

      builder.ConfigureKestrel(options =>
      {
         options.ListenAnyIP(port);
      });

      return builder;
   }
}
