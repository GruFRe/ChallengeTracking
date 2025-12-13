using Microsoft.EntityFrameworkCore;
// Auth stuff to bemoved later on
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using Scalar.AspNetCore;

using ChallengeBackend.Infrastructure;
using ChallengeBackend.Models;
using ChallengeBackend.Applikation.Interfaces;
using ChallengeBackend.Applikation.Services;
using ChallengeBackend.Api.Endpoints;
using ChallengeBackend.Infrastructure.Data;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext> (options => 
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"))); 

// Authentication Stuff
builder.Services.AddIdentityCore<User>()
    .AddRoles<IdentityRole<Guid>>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();
var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!));
 
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ClockSkew = TimeSpan.Zero
        };
    });
 
builder.Services.AddAuthorization();
builder.Services.AddScoped<IAuthService, AuthService>();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<DbSeeder>();

// Add ChallengeService to "App"
builder.Services.AddScoped<IChallengeService, ChallengeServiceEF>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // Scalar hosturl/scalar/v1
    app.MapScalarApiReference();
    // Add DBSeeder here too if adjusted to current state, forgot that tbh
    using (var scope = app.Services.CreateScope())
    {
        var seeder = scope.ServiceProvider.GetRequiredService<DbSeeder>();
        await seeder.SeedAsync();
    }
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndpoints();
app.ChallengeEndpoints();

app.MapGet("/", () => "Working");
app.MapGet("/restricted", [Authorize] async (ClaimsPrincipal user) => {
    try{
        var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return Results.Ok(200);
    }
    catch
    {
        return Results.BadRequest("Access denied");     
    }

});

app.Run();