using ABP.Infrastructure.Security;
using Serilog;
using ABP.Persistence.Seeds;
using ABP.WebAPI.Handlers;
using ABP.Application;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using ABP.Infrastructure;
using ABP.Infrastructure.Identity;
using ABP.Persistence;
using ABP.Persistence.Contexts;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services);
});

builder.Services.AddControllers();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddBankingIdentity();
builder.Services.AddBankingSecurity();

var jwtKey = builder.Configuration["JwtSettings:Key"]
    ?? throw new InvalidOperationException(
        "JWT key is missing.");

var issuer = builder.Configuration["JwtSettings:Issuer"];
var audience = builder.Configuration["JwtSettings:Audience"];

builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.IncludeErrorDetails = false;

        options.TokenValidationParameters =
            new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = issuer,
            ValidAudience = audience,

            IssuerSigningKey = new SymmetricSecurityKey(
                Convert.FromBase64String(jwtKey)),

            ValidAlgorithms = new[]
            {
                SecurityAlgorithms.HmacSha256
            },

            NameClaimType = "name",
            RoleClaimType = "role",
            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var principal = context.Principal;

                var userId = principal?
                    .FindFirst("sub")?.Value;

                var stamp = principal?
                    .FindFirst("security_stamp")?.Value;

                var role = principal?
                    .FindFirst("role")?.Value;

                if (string.IsNullOrEmpty(userId) ||
                    string.IsNullOrEmpty(stamp) ||
                    (role != "Administrador" &&
                     role != "Comercio"))
                {
                    context.Fail("Invalid authentication.");
                    return;
                }

                var users = context.HttpContext
                    .RequestServices
                    .GetRequiredService<UserManager<ApplicationUser>>();

                var user = await users.FindByIdAsync(userId);

                if (user == null ||
                    !user.IsActive ||
                    user.SecurityStamp != stamp ||
                    !await users.IsInRoleAsync(user, role))
                {
                    context.Fail("Invalid authentication.");
                    return;
                }

                if (role == "Comercio")
                {
                    var commerceId = principal?
                        .FindFirst("commerceId")?.Value;

                    if (!user.CommerceId.HasValue ||
                        commerceId != user.CommerceId.Value.ToString())
                    {
                        context.Fail("Invalid commerce.");
                        return;
                    }

                    var db = context.HttpContext
                        .RequestServices
                        .GetRequiredService<ApplicationDbContext>();

                    var active = await db.Commerces.AnyAsync(x =>
                        x.Id == user.CommerceId.Value &&
                        x.IsActive);

                    if (!active)
                    {
                        context.Fail("Inactive commerce.");
                    }
                }
            }
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy =
        new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build();
});

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Artemis Banking Pro API",
        Version = "v1",
        Description = "Digital banking and Hermes Pay API"
    });

    options.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter your JWT token."
        });

    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
});

var app = builder.Build();

app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] =
        "nosniff";

    context.Response.Headers["X-Frame-Options"] =
        "DENY";

    context.Response.Headers["Referrer-Policy"] =
        "no-referrer";

    context.Response.Headers["Permissions-Policy"] =
        "camera=(), microphone=(), geolocation=()";

    await next();
});

app.UseSerilogRequestLogging();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    await IdentitySeeder.SeedAsync(app.Services);
    await CommerceSeeder.SeedAsync(app.Services);
}

app.Run();







