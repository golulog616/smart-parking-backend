namespace dotnet_business_api.DTOs;

//  1. EV CHARGING DTOs 

// Response for GET /api/ev/stations
public record EvStationDto(
    long StationId,
    string Code,
    long LocationId,
    string LocationName,
    string ChargerType,
    decimal PowerKw,
    decimal RatePerKwh,
    decimal IdleFeePerMinute,
    string Status
);

// Request for POST /api/ev/reserve
public record ReserveEvStationRequestDto(
    long UserId,
    long StationId,
    long? BookingId,
    string VehicleNo,
    DateTime StartTime,
    int DurationHours = 1
);

// Request for POST /api/ev/complete/{reservationId}
public record CompleteEvSessionRequestDto(
    decimal KwhConsumed,
    int IdleMinutes = 0 // Extra minutes car stayed plugged in after 100% battery full
);

// Response for EV Reservation & Completion Receipt (with Idle Fee Alert!)
public record EvReservationResponseDto(
    long EvReservationId,
    long UserId,
    long StationId,
    string StationCode,
    string VehicleNo,
    DateTime StartTime,
    DateTime EndTime,
    decimal KwhConsumed,
    int IdleMinutes,
    decimal EnergyCharge,
    decimal IdleFeeCharge,
    decimal TotalAmount,
    string Status,
    string? IdleFeeAlertMessage
);

//2. STATISTICAL OCCUPANCY PREDICTION DTOs

// Response for GET /api/prediction/occupancy/{locationId}?targetDateTime=...
public record OccupancyPredictionResponseDto(
    long LocationId,
    string LocationName,
    DateTime TargetDateTime,
    string DayOfWeek,
    int TargetHour,
    int TotalSlots,
    int HistoricalSampleCount,
    double PredictedOccupancyPercent,
    int ExpectedAvailableSlots,
    string DemandLevel,          // "LOW", "MODERATE", "HIGH", "PEAK"
    string RecommendationMessage // Actionable advice for drivers & admins
);
