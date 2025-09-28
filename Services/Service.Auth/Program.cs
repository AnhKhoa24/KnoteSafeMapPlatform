
using Service.Auth.Common;
using Service.Auth.Context;

var builder = WebApplication.CreateBuilder(args);
{
   builder.Services
      .AddAuthDbContext(builder.Configuration)
      .AddCommon()
      .AddControllers();
}

var app = builder.Build();
{
   app.MapControllers();
   app.Run();
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
    db.Database.Migrate(); // Tạo DB + apply migrations nếu chưa có
}