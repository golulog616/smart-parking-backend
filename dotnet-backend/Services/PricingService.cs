using dotnet_business_api.Data;
using dotnet_business_api.DTOs;
using dotnet_business_api.Models.Business;
using dotnet_business_api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace dotnet_business_api.Services;

/// <summary>
/// Database-Driven Dynamic Pricing & Overstay Engine (Strategy Pattern):
/// Calculates IST peak/weekend multipliers, high-occupancy surges, and proportional per-minute overstay charges.
/// </summary>


public class PricingService : IPricingService
{
    private readonly AppDbContext _context;
    private readonly ILogger<PricingService> _logger;

    public PricingService(AppDbContext context, ILogger<PricingService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // 1. GET /api/pricing/{locationId}?hours=2&vehicleType=4W
    public async Task<DynamicPriceResponseDto> CalculateDynamicPriceAsync(
        long locationId, int hours = 1, string vehicleType = "4W")
    {
        _logger.LogInformation("Calculating dynamic price for LocationId={LocationId}, Hours={Hours}, Vehicle={Vehicle}",
            locationId, hours, vehicleType);

        if (hours <= 0) hours = 1;

        var location = await _context.ParkingLocations
            .FirstOrDefaultAsync(l => l.LocationId == locationId)
            ?? throw new KeyNotFoundException($"Parking location with ID {locationId} not found.");

        // 2-Wheeler gets 50% of 4-Wheeler base rate
        decimal baseRate = vehicleType.Equals("2W", StringComparison.OrdinalIgnoreCase)
            ? Math.Round(location.RatePerHour * 0.50m, 2)
            : location.RatePerHour;

        // Fetch active PEAK or WEEKEND rules for this location (or global rules where LocationId == null)
        var activeRules = await _context.PricingRules
            .Where(r => r.IsActive && (r.LocationId == null || r.LocationId == locationId)
                        && (r.RuleType == "PEAK" || r.RuleType == "WEEKEND"))
            .ToListAsync();

        var now = DateTime.UtcNow.AddHours(5.5); // IST Timezone (UTC +5:30)
        var currentDay = now.DayOfWeek.ToString()[..3].ToUpper(); // e.g., "MON", "SAT"
        var currentTime = TimeOnly.FromDateTime(now);

        decimal appliedMultiplier = 1.00m;
        string appliedRuleName = "Standard Rate";

        foreach (var rule in activeRules)
        {
            bool dayMatches = string.IsNullOrWhiteSpace(rule.DaysOfWeek)
                              || rule.DaysOfWeek.ToUpper().Contains(currentDay);

            bool timeMatches = rule.StartTime == null || rule.EndTime == null
                               || (currentTime >= rule.StartTime && currentTime <= rule.EndTime);

            if (dayMatches && timeMatches && rule.Multiplier > appliedMultiplier)
            {
                appliedMultiplier = rule.Multiplier;
                appliedRuleName = rule.Name;
            }
        }

        // High-Occupancy Surge (+20% if location is >= 80% full)
        var totalSlots = await _context.ParkingSlots.CountAsync(s => s.LocationId == locationId);
        var busySlots = await _context.ParkingSlots.CountAsync(s =>
            s.LocationId == locationId && (s.Status == "OCCUPIED" || s.Status == "HELD"));

        double occupancyPct = totalSlots > 0 ? (double)busySlots / totalSlots * 100 : 0;
        decimal occupancySurcharge = occupancyPct >= 80.0
            ? Math.Round(baseRate * hours * 0.20m, 2)
            : 0m;

        decimal subTotal = Math.Round(baseRate * appliedMultiplier * hours, 2);
        decimal finalAmount = subTotal + occupancySurcharge;

        return new DynamicPriceResponseDto(
            location.LocationId,
            location.Name,
            baseRate,
            hours,
            appliedMultiplier,
            appliedRuleName,
            occupancySurcharge,
            subTotal,
            finalAmount
        );
    }

    // 2. GET /api/pricing/rules
    public async Task<List<PricingRule>> GetAllRulesAsync()
    {
        return await _context.PricingRules
            .OrderByDescending(r => r.IsActive)
            .ThenBy(r => r.PricingRuleId)
            .ToListAsync();
    }

    // 3. POST /api/pricing/rules
    public async Task<PricingRule> CreateRuleAsync(CreatePricingRuleRequestDto request)
    {
        var newRule = new PricingRule
        {
            Code = request.Code.Trim().ToUpper(),
            LocationId = request.LocationId,
            RuleType = request.RuleType.Trim().ToUpper(),
            Name = request.Name.Trim(),
            Multiplier = request.Multiplier,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            DaysOfWeek = request.DaysOfWeek?.Trim().ToUpper(),
            GraceMinutes = request.GraceMinutes,
            OverstayPenaltyPerHour = request.OverstayPenaltyPerHour,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.PricingRules.Add(newRule);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created new pricing rule {Code} ({RuleType})", newRule.Code, newRule.RuleType);
        return newRule;
    }
    // 4. POST /api/pricing/overstay (Called by Sameer's Spring Boot at vehicle exit)
    public async Task<OverstayCalculationResponseDto> CalculateOverstayAsync(OverstayCalculationRequestDto request)
    {
        _logger.LogInformation("Calculating overstay: Scheduled={Scheduled}, Actual={Actual}, HourlyRate={Rate}",
            request.ScheduledExitTime, request.ActualExitTime, request.HourlyRate);

        // 1. Check if vehicle exited on or before scheduled exit time (No overstay)
        if (request.ActualExitTime <= request.ScheduledExitTime)
        {
            return new OverstayCalculationResponseDto(
                TotalOverstayMinutes: 0,
                GraceMinutesApplied: 0,
                BillableOverstayMinutes: 0,
                EffectivePenaltyHourlyRate: request.HourlyRate,
                AdditionalCharge: 0m,
                IsOverstayed: false
            );
        }

        // 2. Calculate total extra minutes past scheduled exit time
        int totalOverstayMinutes = (int)Math.Ceiling((request.ActualExitTime - request.ScheduledExitTime).TotalMinutes);

        // 3. Check if an active OVERSTAY rule exists in DB (for grace_minutes & penalty rate)
        var overstayRule = await _context.PricingRules
            .Where(r => r.IsActive && r.RuleType == "OVERSTAY"
                        && (r.LocationId == null || r.LocationId == request.LocationId))
            .OrderByDescending(r => r.LocationId != null) // Prefer location-specific rule over global rule
            .FirstOrDefaultAsync();

        int graceMinutes = overstayRule?.GraceMinutes ?? 0;
        decimal effectiveHourlyRate = (overstayRule != null && overstayRule.OverstayPenaltyPerHour > 0)
            ? overstayRule.OverstayPenaltyPerHour
            : request.HourlyRate;

        // 4. Subtract grace period; if within grace window, additional charge is 0
        int billableMinutes = Math.Max(0, totalOverstayMinutes - graceMinutes);

        // 5. Proportional per-minute calculation: (BillableMinutes / 60) * HourlyRate
        decimal additionalCharge = billableMinutes > 0
            ? Math.Round((billableMinutes / 60m) * effectiveHourlyRate, 2)
            : 0m;

        return new OverstayCalculationResponseDto(
            TotalOverstayMinutes: totalOverstayMinutes,
            GraceMinutesApplied: graceMinutes,
            BillableOverstayMinutes: billableMinutes,
            EffectivePenaltyHourlyRate: effectiveHourlyRate,
            AdditionalCharge: additionalCharge,
            IsOverstayed: billableMinutes > 0
        );
    }
}

