using dotnet_business_api.DTOs;
using dotnet_business_api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_business_api.Controllers;

/// <summary>
/// Exposes REST APIs for EV Charging Station discovery, bay reservations, energy + idle-fee billing, and user charging history.
/// </summary>
[ApiController]
[Route("api/ev")]
public class EvController : ControllerBase
{
    private readonly IEvService _evService;
    private readonly ILogger<EvController> _logger;

    public EvController(IEvService evService, ILogger<EvController> logger)
    {
        _evService = evService;
        _logger = logger;
    }

    // 1. GET /api/ev/stations?locationId=1
    [HttpGet("stations")]
    public async Task<IActionResult> GetStations([FromQuery] long? locationId = null)
    {
        _logger.LogInformation("API Hit: GET /api/ev/stations");
        var stations = await _evService.GetAllStationsAsync(locationId);
        return Ok(stations);
    }

    // 2. POST /api/ev/reserve
    [HttpPost("reserve")]
    public async Task<IActionResult> ReserveStation([FromBody] ReserveEvStationRequestDto request)
    {
        _logger.LogInformation("API Hit: POST /api/ev/reserve for StationId={StationId}", request.StationId);
        var reservation = await _evService.ReserveStationAsync(request);
        return Ok(reservation);
    }

    // 3. POST /api/ev/complete/{reservationId}
    [HttpPost("complete/{reservationId:long}")]
    public async Task<IActionResult> CompleteSession(long reservationId, [FromBody] CompleteEvSessionRequestDto request)
    {
        _logger.LogInformation("API Hit: POST /api/ev/complete/{ReservationId}", reservationId);
        var receipt = await _evService.CompleteSessionAsync(reservationId, request);
        return Ok(receipt);
    }

    // 4. GET /api/ev/history/{userId}
    [HttpGet("history/{userId:long}")]
    public async Task<IActionResult> GetUserHistory(long userId)
    {
        _logger.LogInformation("API Hit: GET /api/ev/history/{UserId}", userId);
        var history = await _evService.GetUserReservationHistoryAsync(userId);
        return Ok(history);
    }
}
