using Gateway.Dependency;

var builder = WebApplication.CreateBuilder(args);
{
   builder.Services
    .AddAuthService(builder.Configuration)
    .AddCorsService(builder.Configuration)
    .AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

   builder.WebHost.AddPortGateway(builder.Configuration);
}


var app = builder.Build();
{
   app.UseCors("AllowFrontend");
   app.UseAuthentication();
   app.UseAuthorization();
   // app.UseHttpsRedirection();
   app.MapReverseProxy();
   app.Run();
}

