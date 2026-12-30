using dotnet_business_api.Data;
using dotnet_business_api.DTOs;
using dotnet_business_api.Models.Business;
using dotnet_business_api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace dotnet_business_api.Services;

/// <summary>
/// Manages EV Charging Station discovery, bay reservations, and energy + idle-fee billing.
/// </summary>

public class EvService : IEvService
{
    private readonly AppDbContext _context;
    private readonly ILogger<EvService> _logger;
    public EvService(AppDbContext context, ILogger<EvService> logger)

    {
        _context = context;
        _logger = logger;
    }
    public async Task<List<EvStationDto>> GetAllStationsAsync(long? locationId = null)
    {
        _logger.LogInformation("Fetching EV stations for LocationId={LocationId}", locationId);
        var query = from s in _context.EvChargingStations
                    join l in _context.ParkingLocations on s.LocationId equals l.LocationId
                    where !locationId.HasValue || s.LocationId == locationId.Value
                    orderby s.StationId
                    select new EvStationDto(
                    s.StationId,
                    s.Code,
                    s.LocationId,
                    l.Name,
                    s.ChargerType,
                    s.PowerKw,
                    s.RatePerKwh,
                    s.IdleFeePerMinute,
                    s.Status
                    );
        return await query.ToListAsync();
    }
    public async Task<EvReservationResponseDto> ReserveStationAsync(ReserveEvStationRequestDto request)
    {
        _logger.LogInformation("Reserving EV station {StationId} for User {UserId}", request.StationId, request.UserId);
        using var transaction = await _context.Database.BeginTransactionAsync();
        var station = await _context.EvChargingStations
        .FirstOrDefaultAsync(s => s.StationId == request.StationId)
        ?? throw new KeyNotFoundException($"EV Station with ID {request.StationId} not found.");
        if (!station.Status.Equals("AVAILABLE", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException($"EV Station {station.Code} is currently {station.Status}.");
        int durationHours = request.DurationHours > 0 ? request.DurationHours : 1;
        DateTime startUtc = DateTime.SpecifyKind(request.StartTime, DateTimeKind.Utc);
        DateTime endUtc = startUtc.AddHours(durationHours);
        var reservation = new EvReservation
        {
            UserId = request.UserId,
            StationId = station.StationId,
            BookingId = request.BookingId,
            VehicleNo = request.VehicleNo.Trim().ToUpper(),
            StartTime = startUtc,
            EndTime = endUtc,
            Status = "RESERVED",
            CreatedAt = DateTime.UtcNow
        };
        station.Status = "RESERVED";
        _context.EvReservations.Add(reservation);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return new EvReservationResponseDto(
        reservation.EvReservationId,
        reservation.UserId,
        station.StationId,
        station.Code,
        reservation.VehicleNo,
        reservation.StartTime,
        reservation.EndTime,
        0m,
        0,
        0m,
        0m,
        0m,
        reservation.Status,
        null
        );
    }
    public async Task<EvReservationResponseDto> CompleteSessionAsync(long reservationId, CompleteEvSessionRequestDto request)
    {
        _logger.LogInformation("Completing EV session {ReservationId}", reservationId);
        using var transaction = await _context.Database.BeginTransactionAsync();
        var reservation = await _context.EvReservations
        .FirstOrDefaultAsync(r => r.EvReservationId == reservationId)
        ?? throw new KeyNotFoundException($"EV Reservation {reservationId} not found.");
        var station = await _context.EvChargingStations
        .FirstOrDefaultAsync(s => s.StationId == reservation.StationId)
        ?? throw new KeyNotFoundException($"EV Station {reservation.StationId} not found.");
        decimal kwh = Math.Max(0m, request.KwhConsumed);
        int idleMins = Math.Max(0, request.IdleMinutes);
        decimal energyCharge = Math.Round(kwh * station.RatePerKwh, 2);
        decimal idleFeeCharge = Math.Round(idleMins * station.IdleFeePerMinute, 2);
        decimal totalAmount = energyCharge + idleFeeCharge;
        reservation.KwhConsumed = kwh;
        reservation.IdleMinutes = idleMins;
        reservation.EnergyCharge = energyCharge;
        reservation.IdleFeeCharge = idleFeeCharge;
        reservation.TotalAmount = totalAmount;
        reservation.Status = "COMPLETED";
        station.Status = "AVAILABLE";
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        string? alertMessage = idleMins > 0
        ? $"Idle fee alert: ₹{idleFeeCharge} charged for staying plugged in {idleMins} mins after 100% charge."
        : null;
        return new EvReservationResponseDto(
        reservation.EvReservationId,
        reservation.UserId,
        station.StationId,
        station.Code,
        reservation.VehicleNo,
        reservation.StartTime,
        reservation.EndTime,
        kwh,
        idleMins,
        energyCharge,
        idleFeeCharge,
        totalAmount,
        reservation.Status,
        alertMessage
        );
    }
    public async Task<List<EvReservationResponseDto>> GetUserReservationHistoryAsync(long userId)
    {
        _logger.LogInformation("Fetching EV charging history for UserId={UserId}", userId);

        var query = from r in _context.EvReservations
                    join s in _context.EvChargingStations on r.StationId equals s.StationId
                    where r.UserId == userId
                    orderby r.CreatedAt descending
                    select new EvReservationResponseDto(
                        r.EvReservationId,
                        r.UserId,
                        s.StationId,
                        s.Code,
                        r.VehicleNo,
                        r.StartTime,
                        r.EndTime,
                        r.KwhConsumed,
                        r.IdleMinutes,
                        r.EnergyCharge,
                        r.IdleFeeCharge,
                        r.TotalAmount,
                        r.Status,
                        r.IdleMinutes > 0
                            ? $"Idle fee: ₹{r.IdleFeeCharge} ({r.IdleMinutes} mins)"
                            : null
                    );

        return await query.ToListAsync();
    }

}

