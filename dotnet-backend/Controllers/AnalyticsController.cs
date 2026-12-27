using dotnet_business_api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_business_api.Controllers;

/// <summary>
/// Exposes read-only REST endpoints for the React Admin Dashboard analytics cards and charts.
/// </summary>

[ApiController]
[Route("api/analytics")]
public class AnalyticsController : ControllerBase
{
    private readonly IAnalyticsService _analyticsService;
    private readonly ILogger<AnalyticsController> _logger;

    public AnalyticsController(
        IAnalyticsService analyticsService,
        ILogger<AnalyticsController> logger)
    {
        _analyticsService = analyticsService;
        _logger = logger;
    }

    // 1. GET /api/analytics/overview
    [HttpGet("overview")]
    public async Task<IActionResult> GetOverview()
    {
        _logger.LogInformation("API Hit: GET /api/analytics/overview");
        var result = await _analyticsService.GetOverviewAsync();
        return Ok(result);
    }

    // 2. GET /api/analytics/revenue
    [HttpGet("revenue")]
    public async Task<IActionResult> GetMonthlyRevenue()
    {
        _logger.LogInformation("API Hit: GET /api/analytics/revenue");
        var result = await _analyticsService.GetMonthlyRevenueAsync();
        return Ok(result);
    }

    // 3. GET /api/analytics/occupancy
    [HttpGet("occupancy")]
    public async Task<IActionResult> GetOccupancy()
    {
        _logger.LogInformation("API Hit: GET /api/analytics/occupancy");
        var result = await _analyticsService.GetOccupancyAsync();
        return Ok(result);
    }

    // 4. GET /api/analytics/popular-locations
    [HttpGet("popular-locations")]
    public async Task<IActionResult> GetPopularLocations()
    {
        _logger.LogInformation("API Hit: GET /api/analytics/popular-locations");
        var result = await _analyticsService.GetPopularLocationsAsync();
        return Ok(result);
    }

    // 5. GET /api/analytics/vehicle-distribution
    [HttpGet("vehicle-distribution")]
    public async Task<IActionResult> GetVehicleDistribution()
    {
        _logger.LogInformation("API Hit: GET /api/analytics/vehicle-distribution");
        var result = await _analyticsService.GetVehicleDistributionAsync();
        return Ok(result);
    }
}
