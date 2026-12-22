namespace dotnet_business_api.DTOs;

// 1. Request for POST /api/payments/create
public record CreatePaymentRequestDto(
    long BookingId,
    decimal Amount,
    string PaymentMethod = "UPI" // "UPI", "CARD", "CASH", "NET_BANKING"
);

// 2. Request for POST /api/payments/verify
public record VerifyPaymentRequestDto(
    long PaymentId,
    string? GatewayTransactionId,
    bool IsGatewaySuccess = true
);

// 3. Request for POST /api/payments/pay (Matches Aniket's paymentService.js directly!)
public record DirectPayRequestDto(
    long BookingId,
    decimal Amount,
    string PaymentMethod = "UPI",
    string CollectedByRole = "CUSTOMER" // "CUSTOMER" or "STAFF"
);

// 4. Unified Response for Payment Verification & Receipt
public record PaymentResponseDto(
    long PaymentId,
    long BookingId,
    string BookingCode,
    decimal Amount,
    string PaymentMethod,
    string TransactionId,
    string PaymentStatus, // PENDING,PAID,FAILED,REFUNDED
    string BookingStatus,
    string SlotStatus,
    DateTime? PaidAt
);
