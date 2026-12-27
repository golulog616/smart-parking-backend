using dotnet_business_api.Data;
using dotnet_business_api.Services;
using dotnet_business_api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
// 1. Configure Serilog
using dotnet_business_api.Middleware;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/parking-api-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

/// <summary>
/// Composition Root & Middleware Pipeline:
/// Configures Serilog structured file logging, EF Core Npgsql, SOLID Dependency Injection (Scoped interfaces),
/// Swagger OpenAPI, CORS, and Global Exception Handling Middleware.
/// </summary>

var builder = WebApplication.CreateBuilder(args);

// Use Serilog as the primary logger
builder.Host.UseSerilog();

// Add services to the container.

builder.Services.AddControllers();

// 3. Register PostgreSQL Database (EF Core + Npgsql)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Register Business Services (SOLID: Dependency Inversion)
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
builder.Services.AddScoped<IPricingService, PricingService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IMembershipRewardService, MembershipRewardService>();


// 2. Register Swagger / OpenAPI generator
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. Configure CORS for React Frontend (Port 5173)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Global Exception Handler kept top of middleware pipeline
app.UseMiddleware<ExceptionMiddleware>();

// Log every incoming HTTP request automatically
app.UseSerilogRequestLogging();

// 4. Enable Swagger UI in Developmentif (app.Environment.IsDevelopment())
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowReactFrontend");

app.UseAuthorization();

app.MapControllers();

Log.Information("Smart Parking Business API starting on http://localhost:5000");

app.Run();
