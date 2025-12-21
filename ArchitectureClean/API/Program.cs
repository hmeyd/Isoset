using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using ArchitectureClean.Infrastructure.Repositories;


// Domain & Application
using ArchitectureClean.Domain.Interfaces;
using ArchitectureClean.Application.Services;
using ArchitectureClean.Application.DTOs;
using ArchitectureClean.Infrastructure;
using ArchitectureClean.Infrastructure.Data;


// FluentValidation
using FluentValidation;
using FluentValidation.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

/* -----------------------------
   🗄️ DATABASE CONTEXT
------------------------------*/
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("ArchitectureClean.Infrastructure")
    )
);


/* -----------------------------
   🔧 DEPENDENCY INJECTION
------------------------------*/
// Repositories
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<ICommandeRepository, CommandeRepository>();

// Services
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<ICommandeService, CommandeService>();
builder.Services.AddScoped<IAuthService, AuthService>();

/* -----------------------------
   ✅ FLUENT VALIDATION
------------------------------*/
builder.Services.AddFluentValidationAutoValidation();

/* -----------------------------
   🔐 AUTHENTICATION / JWT
------------------------------*/
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            RoleClaimType = ClaimTypes.Role,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration.GetValue<string>("JwtKey"))
            )
        };
    });

builder.Services.AddAuthorization();

/* -----------------------------
   🌍 CORS
------------------------------*/
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins("https://monsite.com")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

/* -----------------------------
   💡 API + SWAGGER
------------------------------*/
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

/* -----------------------------
   🚀 BUILD APP
------------------------------*/
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Clean API V1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseCors("FrontendPolicy");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
