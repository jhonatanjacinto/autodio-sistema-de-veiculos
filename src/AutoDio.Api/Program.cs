using AutoDio.Api.DatabaseContext;
using AutoDio.Api.Endpoints;
using AutoDio.Api.Extensions;
using AutoDio.Api.Middlewares;
using AutoDio.Api.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<VeiculosRepository>();
builder.Services.AddScoped<GlobalExceptionHandlerMiddleware>();
builder.Services.AddDbContext<AutoDioDbContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("SqliteConnectionDb"));
});

var jwtSettings = builder.Configuration.GetSection("JwtSettings");
builder.Services.AddAuthorization();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearerAuthHandler(jwtSettings);

var app = builder.Build();

app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

app.MapVeiculosEndpoints();
app.MapFallbackEndpoints();

app.Run();