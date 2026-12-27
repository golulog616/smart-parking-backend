using dotnet_business_api.DTOs;
using dotnet_business_api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_business_api.Controllers;
/// <summary>
/// Exposes REST APIs for dynamic parking price estimation, admin pricing rules, and gate-exit overstay calculation.
/// </summary>

[ApiController]
[Route("api/pricing")]
public class PricingController : ControllerBase
{
    private readonly IPricingService _pricingService;
    private readonly ILogger<PricingController> _logger;

    public PricingController(
        IPricingService pricingService,
        ILogger<PricingController> logger)
    {
        _pricingService = pricingService;
        _logger = logger;
    }

    // 1. GET /api/pricing/{locationId}?hours=2&vehicleType=4W
    [HttpGet("{locationId:long}")]
    public async Task<IActionResult> GetDynamicPrice(
        long locationId,
        [FromQuery] int hours = 1,
        [FromQuery] string vehicleType = "4W")
    {
        _logger.LogInformation("API Hit: GET /api/pricing/{LocationId}", locationId);
        var result = await _pricingService.CalculateDynamicPriceAsync(locationId, hours, vehicleType);
        return Ok(result);
    }

    // 2. GET /api/pricing/rules (View all active & inactive pricing rules)
    [HttpGet("rules")]
    public async Task<IActionResult> GetAllRules()
    {
        _logger.LogInformation("API Hit: GET /api/pricing/rules");
        var rules = await _pricingService.GetAllRulesAsync();
        return Ok(rules);
    }

    // 3. POST /api/pricing/rules (Admin creates a new PEAK / WEEKEND / OVERSTAY rule)
    [HttpPost("rules")]
    public async Task<IActionResult> CreateRule([FromBody] CreatePricingRuleRequestDto request)
    {
        _logger.LogInformation("API Hit: POST /api/pricing/rules ({Code})", request.Code);
        var created = await _pricingService.CreateRuleAsync(request);
        return CreatedAtAction(nameof(GetAllRules), new { id = created.PricingRuleId }, created);
    }

    // 4. POST /api/pricing/overstay (Called by Sameer's Spring Boot at exit)
    [HttpPost("overstay")]
    public async Task<IActionResult> CalculateOverstay([FromBody] OverstayCalculationRequestDto request)
    {
        _logger.LogInformation("API Hit: POST /api/pricing/overstay");
        var result = await _pricingService.CalculateOverstayAsync(request);
        return Ok(result);
    }
}
