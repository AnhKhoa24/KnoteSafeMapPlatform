

using Service.Auth.Context;
using UserService.Common.Services;
using UserService.Contracts;

var builder = WebApplication.CreateBuilder(args);
{
   builder.Services
      .AddUserContext(builder.Configuration)
      .AddControllers();

   builder.Services.Configure<GeoApiSettings>(builder.Configuration.GetSection("GeoApi"));
   builder.Services.AddHttpClient();
   builder.Services.AddScoped<GeoService>();
}

var app = builder.Build();
{
   app.MapControllers();
   app.Run();
}

