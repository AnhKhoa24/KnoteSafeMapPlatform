using Microsoft.AspNetCore.Server.Kestrel.Core;
using NotificationService.Context;
using NotificationService.Hubs;
using NotificationService.Services;

var builder = WebApplication.CreateBuilder(args);

var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowDynamicOrigin", policy =>
    {
        policy
            .WithOrigins(allowedOrigins!)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5070, o => o.Protocols = HttpProtocols.Http1);
    options.ListenAnyIP(5080, o => o.Protocols = HttpProtocols.Http2);
});

builder.Services.AddScoped<RescueMapHubService>();
builder.Services.AddSignalR();
builder.Services.AddNotiDbContext(builder.Configuration);
builder.Services.AddGrpc();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.UseCors("AllowDynamicOrigin");

app.MapControllers();
app.MapHub<NotificationHub>("/hub/notifications");
app.MapHub<RescueMapHub>("/hub/rescuemap");
app.MapGrpcService<NotificationGrpcService>();

app.Run();
