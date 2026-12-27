using dotnet_business_api.Data;
using dotnet_business_api.DTOs;
using dotnet_business_api.Models.Core;
using dotnet_business_api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace dotnet_business_api.Services;

/// <summary>
/// Sandbox Payment Gateway & Receipt Service:
/// Executes atomic ACID database transactions (BeginTransactionAsync) to synchronize Payment, Booking, and Slot states.
/// </summary>

public class PaymentService : IPaymentService
{
    private readonly AppDbContext _context;
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(AppDbContext context, ILogger<PaymentService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // Helper: Maps frontend labels ("WALLET", "CREDIT_CARD") to DB CHECK constraint ('UPI','CARD','CASH','NET_BANKING')
    private static string NormalizeMethod(string method)
    {
        var upper = (method ?? "UPI").Trim().ToUpper();
        return upper switch
        {
            "UPI" => "UPI",
            "CARD" or "CREDIT_CARD" or "DEBIT_CARD" => "CARD",
            "CASH" => "CASH",
            "NET_BANKING" or "WALLET" => "NET_BANKING",
            _ => "UPI"
        };
    }

    // 1. POST /api/payments/create (Initiates a PENDING sandbox payment)
    public async Task<PaymentResponseDto> CreatePaymentAsync(CreatePaymentRequestDto request)
    {
        _logger.LogInformation("Initiating payment for BookingId={BookingId}, Amount={Amount}",
            request.BookingId, request.Amount);

        var booking = await _context.Bookings
            .FirstOrDefaultAsync(b => b.BookingId == request.BookingId)
            ?? throw new KeyNotFoundException($"Booking with ID {request.BookingId} not found.");

        var slot = await _context.ParkingSlots
            .FirstOrDefaultAsync(s => s.SlotId == booking.SlotId)
            ?? throw new KeyNotFoundException($"Slot with ID {booking.SlotId} not found.");

        var payment = new Payment
        {
            BookingId = booking.BookingId,
            Amount = request.Amount > 0 ? request.Amount : booking.Amount,
            PaymentMethod = NormalizeMethod(request.PaymentMethod),
            Status = "PENDING",
            TransactionId = null,
            PaidAt = null,
            CreatedAt = DateTime.UtcNow
        };

        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();

        return new PaymentResponseDto(
            payment.PaymentId,
            booking.BookingId,
            booking.Code,
            payment.Amount,
            payment.PaymentMethod,
            payment.TransactionId ?? "PENDING_VERIFICATION",
            payment.Status,
            booking.Status,
            slot.Status,
            payment.PaidAt
        );
    }

    // 2. POST /api/payments/verify (Confirms payment -> Updates Booking to CONFIRMED & Slot to HELD)
    public async Task<PaymentResponseDto> VerifyPaymentAsync(VerifyPaymentRequestDto request)
    {
        _logger.LogInformation("Verifying payment PaymentId={PaymentId}, Success={Success}",
            request.PaymentId, request.IsGatewaySuccess);

        using var transaction = await _context.Database.BeginTransactionAsync();

        var payment = await _context.Payments
            .FirstOrDefaultAsync(p => p.PaymentId == request.PaymentId)
            ?? throw new KeyNotFoundException($"Payment with ID {request.PaymentId} not found.");

        var booking = await _context.Bookings
            .FirstOrDefaultAsync(b => b.BookingId == payment.BookingId)
            ?? throw new KeyNotFoundException($"Booking with ID {payment.BookingId} not found.");

        var slot = await _context.ParkingSlots
            .FirstOrDefaultAsync(s => s.SlotId == booking.SlotId)
            ?? throw new KeyNotFoundException($"Slot with ID {booking.SlotId} not found.");

        if (!request.IsGatewaySuccess)
        {
            payment.Status = "FAILED";
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return new PaymentResponseDto(
                payment.PaymentId,
                booking.BookingId,
                booking.Code,
                payment.Amount,
                payment.PaymentMethod,
                "FAILED_TXN",
                payment.Status,
                booking.Status,
                slot.Status,
                null
            );
        }

        // Gateway Verified -> Update Payment, Booking & Slot atomically
        payment.Status = "PAID";
        payment.TransactionId = string.IsNullOrWhiteSpace(request.GatewayTransactionId)
            ? $"TXN-{DateTime.UtcNow:yyyyMMddHHmmss}-{payment.PaymentId}"
            : request.GatewayTransactionId.Trim();
        payment.PaidAt = DateTime.UtcNow;

        if (booking.Status == "PENDING")
        {
            booking.Status = "CONFIRMED";
        }

        if (slot.Status == "AVAILABLE")
        {
            slot.Status = "HELD";
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        _logger.LogInformation("Payment {PaymentId} verified (PAID). Booking {BookingCode} -> CONFIRMED, Slot {SlotCode} -> HELD",
            payment.PaymentId, booking.Code, slot.Code);

        return new PaymentResponseDto(
            payment.PaymentId,
            booking.BookingId,
            booking.Code,
            payment.Amount,
            payment.PaymentMethod,
            payment.TransactionId,
            payment.Status,
            booking.Status,
            slot.Status,
            payment.PaidAt
        );
    }
    // 3. POST /api/payments/pay (Direct 1-Step Payment for Aniket's React Customer & Staff Desk)
    public async Task<PaymentResponseDto> ProcessDirectPayAsync(DirectPayRequestDto request)
    {
        _logger.LogInformation("Direct Pay: BookingId={BookingId}, Role={Role}, Method={Method}",
            request.BookingId, request.CollectedByRole, request.PaymentMethod);

        using var transaction = await _context.Database.BeginTransactionAsync();

        var booking = await _context.Bookings
            .FirstOrDefaultAsync(b => b.BookingId == request.BookingId)
            ?? throw new KeyNotFoundException($"Booking with ID {request.BookingId} not found.");

        var slot = await _context.ParkingSlots
            .FirstOrDefaultAsync(s => s.SlotId == booking.SlotId)
            ?? throw new KeyNotFoundException($"Slot with ID {booking.SlotId} not found.");

        var nowUtc = DateTime.UtcNow;
        var txnRef = $"TXN-{booking.Code}-{nowUtc:HHmmss}";

        var payment = new Payment
        {
            BookingId = booking.BookingId,
            Amount = request.Amount > 0 ? request.Amount : booking.Amount,
            PaymentMethod = NormalizeMethod(request.PaymentMethod),
            Status = "PAID",
            TransactionId = txnRef,
            PaidAt = nowUtc,
            CreatedAt = nowUtc
        };

        _context.Payments.Add(payment);

        // Staff collecting gate payment on exit releases slot; Customer online payment holds slot
        if (request.CollectedByRole.Equals("STAFF", StringComparison.OrdinalIgnoreCase))
        {
            booking.Status = "COMPLETED";
            slot.Status = "AVAILABLE";
        }
        else
        {
            if (booking.Status == "PENDING") booking.Status = "CONFIRMED";
            if (slot.Status == "AVAILABLE") slot.Status = "HELD";
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return new PaymentResponseDto(
            payment.PaymentId,
            booking.BookingId,
            booking.Code,
            payment.Amount,
            payment.PaymentMethod,
            txnRef,
            payment.Status,
            booking.Status,
            slot.Status,
            payment.PaidAt
        );
    }

    // 4. GET /api/payments/history?userId=1
    public async Task<List<PaymentResponseDto>> GetPaymentHistoryAsync(long? userId = null)
    {
        var query = from p in _context.Payments
                    join b in _context.Bookings on p.BookingId equals b.BookingId
                    join s in _context.ParkingSlots on b.SlotId equals s.SlotId
                    where !userId.HasValue || b.UserId == userId.Value
                    orderby p.CreatedAt descending
                    select new PaymentResponseDto(
                        p.PaymentId,
                        b.BookingId,
                        b.Code,
                        p.Amount,
                        p.PaymentMethod,
                        p.TransactionId ?? "N/A",
                        p.Status,
                        b.Status,
                        s.Status,
                        p.PaidAt
                    );

        return await query.ToListAsync();
    }

    // 5. GET /api/payments/{id}
    public async Task<PaymentResponseDto> GetPaymentByIdAsync(long paymentId)
    {
        var result = await (from p in _context.Payments
                            join b in _context.Bookings on p.BookingId equals b.BookingId
                            join s in _context.ParkingSlots on b.SlotId equals s.SlotId
                            where p.PaymentId == paymentId
                            select new PaymentResponseDto(
                                p.PaymentId,
                                b.BookingId,
                                b.Code,
                                p.Amount,
                                p.PaymentMethod,
                                p.TransactionId ?? "N/A",
                                p.Status,
                                b.Status,
                                s.Status,
                                p.PaidAt
                            )).FirstOrDefaultAsync();

        return result ?? throw new KeyNotFoundException($"Payment with ID {paymentId} not found.");
    }
}

