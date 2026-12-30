using dotnet_business_api.Data;
using dotnet_business_api.DTOs;
using dotnet_business_api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace dotnet_business_api.Services;

/// <summary>
/// Statistical Occupancy Forecasting Service:
/// Combines historical booking density for the matching Day-of-Week and Hour-of-Day
/// with live slot utilization using weighted statistical blending.
/// </summary>
public class PredictionService : IPredictionService
{
    private readonly AppDbContext _context;
    private readonly ILogger<PredictionService> _logger;

    public PredictionService(AppDbContext context, ILogger<PredictionService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET /api/prediction/occupancy/{locationId}?targetDateTime=2026-12-28T18:00:00Z
    public async Task<OccupancyPredictionResponseDto> PredictOccupancyAsync(
        long locationId, DateTime? targetDateTime = null)
    {
        var location = await _context.ParkingLocations
            .FirstOrDefaultAsync(l => l.LocationId == locationId)
            ?? throw new KeyNotFoundException($"Parking location with ID {locationId} not found.");

        int totalSlots = await _context.ParkingSlots
            .CountAsync(s => s.LocationId == locationId);

        if (totalSlots == 0)
        {
            return new OccupancyPredictionResponseDto(
                locationId, location.Name, DateTime.UtcNow.AddHours(5.5),
                "N/A", 0, 0, 0, 0.0, 0, "LOW",
                "No parking slots configured for this location yet."
            );
        }

        // Convert target time to IST (UTC +5:30)
        DateTime targetIst = targetDateTime.HasValue
            ? DateTime.SpecifyKind(targetDateTime.Value, DateTimeKind.Utc).AddHours(5.5)
            : DateTime.UtcNow.AddHours(5.5);

        DayOfWeek targetDay = targetIst.DayOfWeek;
        int targetHour = targetIst.Hour;

        // 1. Fetch non-cancelled historical bookings at this location
        var locationBookings = await _context.Bookings
            .Where(b => b.LocationId == locationId && b.Status != "CANCELLED")
            .Select(b => new { b.StartTime, b.EndTime })
            .ToListAsync();

        // Count bookings overlapping the target Hour-of-Day on the same Day-of-Week
        var matchingDayBookings = locationBookings
            .Where(b => b.StartTime.AddHours(5.5).DayOfWeek == targetDay)
            .ToList();

        int overlappingCount = matchingDayBookings.Count(b =>
        {
            int startHr = b.StartTime.AddHours(5.5).Hour;
            int endHr = b.EndTime.AddHours(5.5).Hour;
            if (endHr < startHr) endHr = 23;
            return targetHour >= startHr && targetHour <= endHr;
        });

        // Distinct historical weeks sampled for this day-of-week
        int distinctDatesSampled = matchingDayBookings
            .Select(b => b.StartTime.AddHours(5.5).Date)
            .Distinct()
            .Count();

        double historicalAvgOccupied = distinctDatesSampled > 0
            ? (double)overlappingCount / distinctDatesSampled
            : 0.0;

        double historicalOccupancyPct = Math.Min(100.0, (historicalAvgOccupied / totalSlots) * 100.0);

        // 2. Baseline heuristic (Time-of-day + Weekend factor) for cold-start locations
        bool isWeekend = targetDay == DayOfWeek.Saturday || targetDay == DayOfWeek.Sunday;
        bool isPeakHour = (targetHour >= 9 && targetHour <= 11) || (targetHour >= 17 && targetHour <= 21);

        double baselinePct = 35.0;
        if (isWeekend) baselinePct += 20.0;
        if (isPeakHour) baselinePct += 25.0;

        // 3. Weighted Statistical Blend (70% historical data if available, else baseline blend)
        double predictedPct = distinctDatesSampled >= 2
            ? Math.Round((historicalOccupancyPct * 0.75) + (baselinePct * 0.25), 1)
            : Math.Round((historicalOccupancyPct * 0.40) + (baselinePct * 0.60), 1);

        predictedPct = Math.Clamp(predictedPct, 0.0, 100.0);

        int expectedOccupied = (int)Math.Round((predictedPct / 100.0) * totalSlots);
        int expectedAvailable = Math.Max(0, totalSlots - expectedOccupied);

        string demandLevel;
        string recommendation;

        if (predictedPct >= 80.0)
        {
            demandLevel = "PEAK";
            recommendation = "Very high demand expected. Reserve your slot in advance to avoid waiting.";
        }
        else if (predictedPct >= 60.0)
        {
            demandLevel = "HIGH";
            recommendation = "Busy window expected. Booking 30 minutes early is recommended.";
        }
        else if (predictedPct >= 35.0)
        {
            demandLevel = "MODERATE";
            recommendation = "Steady traffic expected. Good availability across regular slots.";
        }
        else
        {
            demandLevel = "LOW";
            recommendation = "Low traffic window. Plenty of open slots available for walk-in parking.";
        }

        _logger.LogInformation("Predicted {Pct}% ({Demand}) occupancy for LocationId={LocationId} on {Day} at {Hour}:00 IST",
            predictedPct, demandLevel, locationId, targetDay, targetHour);

        return new OccupancyPredictionResponseDto(
            locationId,
            location.Name,
            targetIst,
            targetDay.ToString(),
            targetHour,
            totalSlots,
            matchingDayBookings.Count,
            predictedPct,
            expectedAvailable,
            demandLevel,
            recommendation
        );
    }
}
