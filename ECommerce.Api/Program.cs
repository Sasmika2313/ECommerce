
using System.Runtime.ExceptionServices;
using System.Text;
using ECommerce.Api.Data;
using ECommerce.Api.Middleware;
using ECommerce.Api.Models;
using ECommerce.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// STRUCTURED LOGGING
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.SetMinimumLevel(LogLevel.Information);

// CONTROLLERS AND VALIDATION
builder.Services
    .AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var problem = new ValidationProblemDetails(
                context.ModelState)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation Failed",
                Detail = "One or more validation errors occurred.",
                Instance = context.HttpContext.Request.Path
            };

            problem.Extensions["traceId"] =
                context.HttpContext.TraceIdentifier;

            return new BadRequestObjectResult(problem);
        };
    });

builder.Services.AddOpenApi();

// DATABASE
builder.Services.AddDbContext<ECommerceDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// REPOSITORIES
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();

// SERVICES
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<CartService>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<InventoryService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<UserSeeder>();

// PASSWORD HASHING
builder.Services.AddScoped<
    IPasswordHasher<User>,
    PasswordHasher<User>>();

// CORS
var allowedOrigins =
    builder.Configuration
        .GetSection("Cors:AllowedOrigins")
        .Get<string[]>();

if (allowedOrigins == null || allowedOrigins.Length == 0)
{
    allowedOrigins = ["http://localhost:4200"];
}

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularApp", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// JWT CONFIGURATION
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "JWT Key is missing.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException(
        "JWT Issuer is missing.");

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException(
        "JWT Audience is missing.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.IncludeErrorDetails =
            builder.Environment.IsDevelopment();

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = jwtIssuer,
                ValidAudience = jwtAudience,

                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey)),

                NameClaimType = System.Security.Claims.ClaimTypes.Name,
                RoleClaimType = System.Security.Claims.ClaimTypes.Role,

                ClockSkew = TimeSpan.Zero,

                ValidAlgorithms =
                [
                    SecurityAlgorithms.HmacSha256
                ]
            };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// DATABASE MIGRATIONS AND OPTIONAL USER SEEDING
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<
        ILoggerFactory>().CreateLogger("DatabaseStartup");

    try
    {
        var db = services.GetRequiredService<ECommerceDbContext>();

        if (db.Database.IsRelational())
        {
            await db.Database.MigrateAsync();
            logger.LogInformation(
                "Database migrations completed successfully.");
        }

        if (app.Configuration.GetValue<bool>(
            "SeedUsers:Enabled"))
        {
            var seeder = services.GetRequiredService<UserSeeder>();
            await seeder.SeedAsync();

            logger.LogInformation(
                "User seeding completed successfully.");
        }
    }
    catch (Exception exception)
    {
        logger.LogCritical(
            exception,
            "Database initialization failed.");

        throw;
    }
}

// OPENAPI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseHsts();
}

// MIDDLEWARE PIPELINE
app.UseHttpsRedirection();

app.UseCors("AngularApp");

// Centralized exception handling
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

// API ENDPOINTS
app.MapControllers();

app.Run();

public partial class Program
{
}
