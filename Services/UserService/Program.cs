

using Service.Auth.Context;
using UserService.Common.Services;
using UserService.Contracts;
using UserService.Services;

var builder = WebApplication.CreateBuilder(args);
{
   builder.Services
      .AddUserContext(builder.Configuration)
      .AddControllers();

   builder.Services.Configure<GeoApiSettings>(builder.Configuration.GetSection("GeoApi"));
   builder.Services.AddHttpClient();
   builder.Services.AddScoped<GeoService>();

   builder.Services.Configure<KafkaSettings>(builder.Configuration.GetSection("Kafka"));

   builder.Services.AddSingleton<IKafkaProducerService, KafkaProducerService>();
   builder.Services.AddScoped<IRescueRepository, RescueRepository>();
}

var app = builder.Build();
{
   app.MapControllers();
   app.Run();
}

