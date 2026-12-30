using dotnet_business_api.DTOs;

namespace dotnet_business_api.Services.Interfaces;

/// <summary>
/// Contract for EV Charging Station discovery, bay reservations, and energy + idle-fee billing.
/// </summary>
public interface IEvService
{
    Task<List<EvStationDto>> GetAllStationsAsync(long? locationId = null);
    Task<EvReservationResponseDto> ReserveStationAsync(ReserveEvStationRequestDto request);
    Task<EvReservationResponseDto> CompleteSessionAsync(long reservationId, CompleteEvSessionRequestDto request);
    Task<List<EvReservationResponseDto>> GetUserReservationHistoryAsync(long userId);

}

