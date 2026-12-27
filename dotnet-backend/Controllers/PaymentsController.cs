using dotnet_business_api.DTOs;
using dotnet_business_api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_business_api.Controllers;

/// <summary>
/// Exposes REST APIs for sandbox payment initiation, gateway verification, direct checkout, and receipt history.
/// </summary>

[ApiController]
[Route("api/payments")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    private readonly ILogger<PaymentsController> _logger;

    public PaymentsController(
        IPaymentService paymentService,
        ILogger<PaymentsController> logger)
    {
        _paymentService = paymentService;
        _logger = logger;
    }

    // 1. POST /api/payments/create (Initiates sandbox payment)
    [HttpPost("create")]
    public async Task<IActionResult> CreatePayment([FromBody] CreatePaymentRequestDto request)
    {
        _logger.LogInformation("API Hit: POST /api/payments/create for BookingId={BookingId}", request.BookingId);
        var result = await _paymentService.CreatePaymentAsync(request);
        return CreatedAtAction(nameof(GetPaymentById), new { id = result.PaymentId }, result);
    }

    // 2. POST /api/payments/verify (Gateway verification -> PAID + CONFIRMED + HELD)
    [HttpPost("verify")]
    public async Task<IActionResult> VerifyPayment([FromBody] VerifyPaymentRequestDto request)
    {
        _logger.LogInformation("API Hit: POST /api/payments/verify for PaymentId={PaymentId}", request.PaymentId);
        var result = await _paymentService.VerifyPaymentAsync(request);
        return Ok(result);
    }

    // 3. POST /api/payments/pay (Direct endpoint wired in Aniket's React paymentService.js)
    [HttpPost("pay")]
    public async Task<IActionResult> DirectPay([FromBody] DirectPayRequestDto request)
    {
        _logger.LogInformation("API Hit: POST /api/payments/pay for BookingId={BookingId}", request.BookingId);
        var result = await _paymentService.ProcessDirectPayAsync(request);
        return Ok(result);
    }

    // 4. GET /api/payments/history?userId=1
    [HttpGet("history")]
    public async Task<IActionResult> GetHistory([FromQuery] long? userId = null)
    {
        _logger.LogInformation("API Hit: GET /api/payments/history");
        var history = await _paymentService.GetPaymentHistoryAsync(userId);
        return Ok(history);
    }

    // 5. GET /api/payments/{id}
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetPaymentById(long id)
    {
        _logger.LogInformation("API Hit: GET /api/payments/{Id}", id);
        var payment = await _paymentService.GetPaymentByIdAsync(id);
        return Ok(payment);
    }
}
