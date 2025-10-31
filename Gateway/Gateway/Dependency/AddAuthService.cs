
using System.Text;
using Gateway.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace Gateway.Dependency;

public static partial class AddServicesDependencyInjection
{
   public static IServiceCollection AddAuthService(this IServiceCollection services, IConfiguration configuration)
   {
      services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
         .AddJwtBearer(options =>
         {
            options.TokenValidationParameters = new TokenValidationParameters
            {
               ValidateIssuer = true,
               ValidateAudience = true,
               ValidateLifetime = true,
               ValidateIssuerSigningKey = true,
               ValidIssuer = configuration["JwtSettings:Issuer"],
               ValidAudience = configuration["JwtSettings:Audience"],
               IssuerSigningKey = new SymmetricSecurityKey(
                     Encoding.UTF8.GetBytes(configuration["JwtSettings:Secret"]!)
               )
            };
         });

      var policyConfigs = configuration.GetSection("Authorization").Get<List<AuthorizationPolicyConfig>>()!;

      services.AddAuthorization(options =>
         {
            policyConfigs.ForEach(p =>
               {
                  options.AddPolicy(p.Policy, policy =>
                  {
                     policy.RequireRole(p.RequireRole!);
                  });
               });

            options.AddPolicy("KNOTE_AUTH", p => p.RequireAuthenticatedUser());
         });

      return services;
   }
}