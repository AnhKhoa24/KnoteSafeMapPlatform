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
    options.ListenAnyIP(3000);
});

// ✅ Cho phép Frontend gọi (CORS)
var frontendUrl = builder.Configuration["FrontendUrl"] ?? "http://localhost:5173";

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(frontendUrl)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

// ⚙️ 1️⃣ CORS luôn phải đứng TRƯỚC ReverseProxy
app.UseCors("AllowFrontend");

// ⚙️ 2️⃣ Auth giữ nguyên
app.UseAuthentication();
app.UseAuthorization();

// ⚙️ 3️⃣ Login endpoint
app.MapGet("login", () =>
    Results.SignIn(
        new ClaimsPrincipal(
            new ClaimsIdentity(
                [ new Claim("sub", Guid.NewGuid().ToString()) ],
                BearerTokenDefaults.AuthenticationScheme)),
        authenticationScheme: BearerTokenDefaults.AuthenticationScheme));

// ⚙️ 4️⃣ HTTPS optional
app.UseHttpsRedirection();

// ⚙️ 5️⃣ Cuối cùng mới là reverse proxy
app.MapReverseProxy();

app.Run();
