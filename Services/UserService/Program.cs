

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

   builder.Services.Configure<KafkaSettings>(options =>
   {
      options.BootstrapServers = builder.Configuration["Kafka:BootstrapServers"]!;
      options.Topic = builder.Configuration["Kafka:Topic"]!;
   });

   builder.Services.AddSingleton<IKafkaProducerService, KafkaProducerService>();
}

var app = builder.Build();
{
   app.MapControllers();
   app.Run();
}

