using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace AutoDio.Api.Extensions;

public static class AuthenticationBuilderExtensions
{
    public static AuthenticationBuilder AddJwtBearerAuthHandler(this AuthenticationBuilder builder, IConfigurationSection jwtSettings)
    {
        return builder.AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new()
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings["Issuer"],
                ValidAudience = jwtSettings["Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(jwtSettings["Key"]!))
            };

            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                    if (string.IsNullOrEmpty(token) && context.Request.Cookies.ContainsKey("token"))
                    {
                        token = context.Request.Cookies["token"];
                    }
                    
                    context.Token = token;
                    return Task.CompletedTask;
                }
            };
        });
    }
}