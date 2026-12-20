using dotnet_business_api.DTOs;

namespace dotnet_business_api.Services.Interfaces;

public interface IAnalyticsService
{
    Task<AnalyticsOverviewDto> GetOverviewAsync();
    Task<List<MonthlyRevenueDto>> GetMonthlyRevenueAsync();
    Task<OccupancyAnalyticsDto> GetOccupancyAsync();
    Task<List<PopularLocationDto>> GetPopularLocationsAsync();
    Task<VehicleDistributionDto> GetVehicleDistributionAsync();
}
