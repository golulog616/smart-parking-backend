using dotnet_business_api.DTOs;

namespace dotnet_business_api.Services.Interfaces;

/// <summary>
/// Contract for Statistical Parking Occupancy & Demand Forecasting based on historical booking patterns.
/// </summary>
public interface IPredictionService
{
    Task<OccupancyPredictionResponseDto> PredictOccupancyAsync(long locationId, DateTime? targetDateTime = null);
}
