using dotnet_business_api.DTOs;

namespace dotnet_business_api.Services.Interfaces;

public interface IPaymentService
{
    Task<PaymentResponseDto> CreatePaymentAsync(CreatePaymentRequestDto request);
    Task<PaymentResponseDto> VerifyPaymentAsync(VerifyPaymentRequestDto request);
    Task<PaymentResponseDto> ProcessDirectPayAsync(DirectPayRequestDto request);
    Task<List<PaymentResponseDto>> GetPaymentHistoryAsync(long? userId = null);
    Task<PaymentResponseDto> GetPaymentByIdAsync(long paymentId);
}
