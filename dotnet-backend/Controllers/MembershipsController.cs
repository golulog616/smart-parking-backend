using dotnet_business_api.DTOs;
using dotnet_business_api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_business_api.Controllers;

/// <summary>
/// Exposes REST APIs for Parking Membership Plans and User Subscriptions.
/// </summary>
[ApiController]
[Route("api/memberships")]
public class MembershipsController : ControllerBase
{
    private readonly IMembershipRewardService _service;
    private readonly ILogger<MembershipsController> _logger;

    public MembershipsController(IMembershipRewardService service, ILogger<MembershipsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // 1. GET /api/memberships/plans
    [HttpGet("plans")]
    public async Task<IActionResult> GetPlans()
    {
        _logger.LogInformation("API Hit: GET /api/memberships/plans");
        var plans = await _service.GetAvailablePlansAsync();
        return Ok(plans);
    }

    // 2. POST /api/memberships/subscribe
    [HttpPost("subscribe")]
    public async Task<IActionResult> Subscribe([FromBody] SubscribeMembershipRequestDto request)
    {
        _logger.LogInformation("API Hit: POST /api/memberships/subscribe for UserId={UserId}", request.UserId);
        var status = await _service.SubscribeUserAsync(request);
        return Ok(status);
    }

    // 3. GET /api/memberships/status/{userId}
    [HttpGet("status/{userId:long}")]
    public async Task<IActionResult> GetStatus(long userId)
    {
        _logger.LogInformation("API Hit: GET /api/memberships/status/{UserId}", userId);
        var status = await _service.GetUserMembershipStatusAsync(userId);
        return Ok(status);
    }
}
