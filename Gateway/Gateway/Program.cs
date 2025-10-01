using Microsoft.AspNetCore.Authentication.BearerToken;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));
builder.Services
    .AddAuthentication(BearerTokenDefaults.AuthenticationScheme)
    .AddBearerToken();

builder.WebHost.ConfigureKestrel(options =>
{
    var env = builder.Environment;

    options.ListenAnyIP(3000); 

    //if (env.IsDevelopment())
    //{
    //    options.ListenAnyIP(6001, listenOptions =>
    //    {
    //        listenOptions.UseHttps(); 
    //    });
    //}
});

var app = builder.Build();

app.MapGet("login", () =>
    Results.SignIn(
        new ClaimsPrincipal(
            new ClaimsIdentity(
                [
                    new Claim("sub", Guid.NewGuid().ToString())
                ],
                BearerTokenDefaults.AuthenticationScheme)),
        authenticationScheme: BearerTokenDefaults.AuthenticationScheme));

app.UseHttpsRedirection();
app.MapReverseProxy();
app.Run();
