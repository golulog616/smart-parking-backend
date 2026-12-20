namespace dotnet_business_api.DTOs;

// 1. Maps to React Admin Dashboard Top Stat Cards & Key Highlights (GET /api/analytics/overview)
public record AnalyticsOverviewDto(
    int TotalLocations,
    int TotalSlots,
    int AvailableSlots,
    int OccupiedSlots,
    int TotalUsers,
    int TotalBookings,
    decimal TotalRevenue,
    double OccupancyRate
);

// 2. Maps to React "Monthly Revenue Chart" Jul-Dec bars (GET /api/analytics/revenue)
public record MonthlyRevenueDto(
    string Month,
    decimal Revenue,
    int BookingsCount
);

// 3. Maps to React "Parking Occupancy Rate" progress bar & legend (GET /api/analytics/occupancy)
public record OccupancyAnalyticsDto(
    int TotalSlots,
    int AvailableSlots,
    int HeldSlots,
    int OccupiedSlots,
    int OutOfServiceSlots,
    double OccupancyPercentage
);

// 4. Maps to React "Most Popular Parking Locations" ranked list (GET /api/analytics/popular-locations)
public record PopularLocationDto(
    long LocationId,
    string LocationName,
    int TotalBookings,
    decimal TotalRevenue,
    double SharePercentage
);

// 5. Maps to React "2-Wheeler vs 4-Wheeler" stacked bar & cards (GET /api/analytics/vehicle-distribution)
public record VehicleDistributionDto(
    int TwoWheelerBookings,
    int FourWheelerBookings,
    double TwoWheelerPercentage,
    double FourWheelerPercentage
);
    

