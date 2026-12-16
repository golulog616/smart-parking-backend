// 1. Configure Serilog
using dotnet_business_api.Middleware;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/parking-api-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

// Use Serilog as the primary logger
builder.Host.UseSerilog();

// Add services to the container.

builder.Services.AddControllers();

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
