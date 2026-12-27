using dotnet_business_api.Data;
using dotnet_business_api.DTOs;
using dotnet_business_api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace dotnet_business_api.Services;

/// <summary>
/// Admin Business Intelligence Service: Computes real-time revenue, occupancy rates, popular locations,
/// and 2W/4W distribution using async EF Core LINQ projections and O(1) HashSet lookups.
/// </summary>

public class AnalyticsService : IAnalyticsService
{
    private readonly AppDbContext _context;
    private readonly ILogger<AnalyticsService> _logger;

    // Constructor Injection (SOLID: Dependency Inversion)
    public AnalyticsService(AppDbContext context, ILogger<AnalyticsService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // 1. GET /api/analytics/overview
    public async Task<AnalyticsOverviewDto> GetOverviewAsync()
    {
        _logger.LogInformation("Fetching analytics overview from PostgreSQL");

        var totalLocations = await _context.ParkingLocations.CountAsync();
        var totalSlots = await _context.ParkingSlots.CountAsync();
        var availableSlots = await _context.ParkingSlots.CountAsync(s => s.Status == "AVAILABLE");
        var occupiedSlots = await _context.ParkingSlots.CountAsync(s => s.Status == "OCCUPIED" || s.Status == "HELD");
        var totalUsers = await _context.Users.CountAsync();
        var totalBookings = await _context.Bookings.CountAsync();

        var totalRevenue = await _context.Payments
            .Where(p => p.Status == "PAID")
            .SumAsync(p => (decimal?)p.Amount) ?? 0m;//for non nullable decimal

        var occupancyRate = totalSlots > 0
            ? Math.Round((double)occupiedSlots / totalSlots * 100, 1)
            : 0;

        return new AnalyticsOverviewDto(
            totalLocations,
            totalSlots,
            availableSlots,
            occupiedSlots,
            totalUsers,
            totalBookings,
            totalRevenue,
            occupancyRate
        );
    }

    // 2. GET /api/analytics/revenue
    public async Task<List<MonthlyRevenueDto>> GetMonthlyRevenueAsync()
    {
        _logger.LogInformation("Fetching monthly revenue breakdown");

        var successfulPayments = await _context.Payments
            .Where(p => p.Status == "SUCCESS" && p.PaidAt != null)
            .ToListAsync();

        var monthlyData = successfulPayments
            .GroupBy(p => new { p.PaidAt!.Value.Year, p.PaidAt!.Value.Month })
            .OrderBy(g => g.Key.Year)
            .ThenBy(g => g.Key.Month)
            .Select(g => new MonthlyRevenueDto(
                new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"),
                g.Sum(p => p.Amount),
                g.Count()
            ))
            .ToList();

        return monthlyData;
    }
    // 3. GET /api/analytics/occupancy
    public async Task<OccupancyAnalyticsDto> GetOccupancyAsync()
    {
        _logger.LogInformation("Fetching slot occupancy breakdown");

        var totalSlots = await _context.ParkingSlots.CountAsync();
        var availableSlots = await _context.ParkingSlots.CountAsync(s => s.Status == "AVAILABLE");
        var heldSlots = await _context.ParkingSlots.CountAsync(s => s.Status == "HELD");
        var occupiedSlots = await _context.ParkingSlots.CountAsync(s => s.Status == "OCCUPIED");
        var outOfServiceSlots = await _context.ParkingSlots.CountAsync(s => s.Status == "OUT_OF_SERVICE");

        var activeBusySlots = heldSlots + occupiedSlots;
        var occupancyPercentage = totalSlots > 0
            ? Math.Round((double)activeBusySlots / totalSlots * 100, 1)
            : 0;

        return new OccupancyAnalyticsDto(
            totalSlots,
            availableSlots,
            heldSlots,
            occupiedSlots,
            outOfServiceSlots,
            occupancyPercentage
        );
    }

    // 4. GET /api/analytics/popular-locations
    public async Task<List<PopularLocationDto>> GetPopularLocationsAsync()
    {
        _logger.LogInformation("Fetching popular parking locations ranking");

        var locations = await _context.ParkingLocations.ToListAsync();
        var bookings = await _context.Bookings.ToListAsync();
        var successfulPayments = await _context.Payments
            .Where(p => p.Status == "SUCCESS")
            .ToListAsync();

        var totalBookingsCount = bookings.Count;

        var result = locations.Select(loc =>
        {
            var locBookings = bookings.Where(b => b.LocationId == loc.LocationId).ToList();
            var locBookingIds = locBookings.Select(b => b.BookingId).ToHashSet();

            var locRevenue = successfulPayments
                .Where(p => locBookingIds.Contains(p.BookingId))
                .Sum(p => p.Amount);

            var sharePercentage = totalBookingsCount > 0
                ? Math.Round((double)locBookings.Count / totalBookingsCount * 100, 1)
                : 0;

            return new PopularLocationDto(
                loc.LocationId,
                loc.Name,
                locBookings.Count,
                locRevenue,
                sharePercentage
            );
        })
        .OrderByDescending(x => x.TotalBookings)
        .ToList();

        return result;
    }

    // 5. GET /api/analytics/vehicle-distribution
    public async Task<VehicleDistributionDto> GetVehicleDistributionAsync()
    {
        _logger.LogInformation("Fetching 2W vs 4W vehicle booking distribution");

        var twoWheelerCount = await _context.Bookings.CountAsync(b => b.VehicleType == "2W");
        var fourWheelerCount = await _context.Bookings.CountAsync(b => b.VehicleType == "4W");
        var total = twoWheelerCount + fourWheelerCount;

        var twoWheelerPercent = total > 0
            ? Math.Round((double)twoWheelerCount / total * 100, 1)
            : 0;

        var fourWheelerPercent = total > 0
            ? Math.Round((double)fourWheelerCount / total * 100, 1)
            : 0;

        return new VehicleDistributionDto(
            twoWheelerCount,
            fourWheelerCount,
            twoWheelerPercent,
            fourWheelerPercent
        );
    }
}

