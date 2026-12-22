namespace dotnet_business_api.DTOs;

// 1. Response for GET /api/pricing/{locationId}?hours=2&vehicleType=4W
public record DynamicPriceResponseDto(
    long LocationId,
    string LocationName,
    decimal BaseRatePerHour,
    int Hours,
    decimal AppliedMultiplier,
    string AppliedRuleName,
    decimal OccupancySurcharge,
    decimal SubTotal,
    decimal FinalAmount
);

// 2. Request body for POST /api/pricing/rules (Admin creates a new rule)
public record CreatePricingRuleRequestDto(
    string Code,
    long? LocationId,
    string RuleType,
    string Name,
    decimal Multiplier,
    TimeOnly? StartTime,
    TimeOnly? EndTime,
    string? DaysOfWeek,
    int GraceMinutes,
    decimal OverstayPenaltyPerHour
);

// 3. Request body for POST /api/pricing/overstay (Called by Sameer's Spring Boot at vehicle exit)
public record OverstayCalculationRequestDto(
    DateTime ScheduledExitTime,
    DateTime ActualExitTime,
    decimal HourlyRate,
    long? LocationId
);

// 4. Response for POST /api/pricing/overstay (Displayed on Aniket's Exit Slip)
public record OverstayCalculationResponseDto(
    int TotalOverstayMinutes,
    int GraceMinutesApplied,
    int BillableOverstayMinutes,
    decimal EffectivePenaltyHourlyRate,
    decimal AdditionalCharge,
    bool IsOverstayed
);
