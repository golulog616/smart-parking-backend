using dotnet_business_api.DTOs;
using dotnet_business_api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_business_api.Controllers;

/// <summary>
/// Exposes REST APIs for Loyalty Reward Points (Earn, Redeem, Balance & Auto-Tier Status).
/// </summary>
[ApiController]
[Route("api/rewards")]
public class RewardsController : ControllerBase
{
    private readonly IMembershipRewardService _service;
    private readonly ILogger<RewardsController> _logger;

    public RewardsController(IMembershipRewardService service, ILogger<RewardsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // 1. GET /api/rewards/balance/{userId}
    [HttpGet("balance/{userId:long}")]
    public async Task<IActionResult> GetBalance(long userId)
    {
        _logger.LogInformation("API Hit: GET /api/rewards/balance/{UserId}", userId);
        var balance = await _service.GetRewardBalanceAsync(userId);
        return Ok(balance);
    }

    // 2. POST /api/rewards/earn
    [HttpPost("earn")]
    public async Task<IActionResult> EarnPoints([FromBody] EarnRewardsRequestDto request)
    {
        _logger.LogInformation("API Hit: POST /api/rewards/earn for UserId={UserId}", request.UserId);
        var balance = await _service.EarnPointsAsync(request);
        return Ok(balance);
    }

    // 3. POST /api/rewards/redeem
    [HttpPost("redeem")]
    public async Task<IActionResult> RedeemPoints([FromBody] RedeemRewardsRequestDto request)
    {
        _logger.LogInformation("API Hit: POST /api/rewards/redeem for UserId={UserId}", request.UserId);
        var balance = await _service.RedeemPointsAsync(request);
        return Ok(balance);
    }
}
