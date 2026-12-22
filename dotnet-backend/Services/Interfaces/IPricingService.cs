using dotnet_business_api.DTOs;
using dotnet_business_api.Models.Business;

namespace dotnet_business_api.Services.Interfaces;

public interface IPricingService
{
    Task<DynamicPriceResponseDto> CalculateDynamicPriceAsync(long locationId, int hours = 1, string vehicleType = "4W");
    Task<List<PricingRule>> GetAllRulesAsync();
    Task<PricingRule> CreateRuleAsync(CreatePricingRuleRequestDto request);
    Task<OverstayCalculationResponseDto> CalculateOverstayAsync(OverstayCalculationRequestDto request);
}
