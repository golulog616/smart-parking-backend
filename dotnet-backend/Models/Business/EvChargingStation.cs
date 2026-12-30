using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dotnet_business_api.Models.Business;

/// <summary>
/// Represents an EV Charging Station linked to a parking location (Fast DC / Standard AC chargers).
/// </summary>
[Table("ev_charging_stations")]
public class EvChargingStation
{
    [Key]
    [Column("station_id")]
    public long StationId { get; set; }

    [Column("code")]
    public string Code { get; set; } = string.Empty; // e.g. "EV-LOC1-01"

    [Column("location_id")]
    public long LocationId { get; set; } // Foreign key to parking_locations(location_id)

    [Column("charger_type")]
    public string ChargerType { get; set; } = "FAST_DC"; // "STANDARD_AC" (7.4kW) or "FAST_DC" (50kW)

    [Column("power_kw", TypeName = "decimal(6,2)")]
    public decimal PowerKw { get; set; } = 22.00m;

    [Column("rate_per_kwh", TypeName = "decimal(10,2)")]
    public decimal RatePerKwh { get; set; } = 18.00m;

    [Column("idle_fee_per_minute", TypeName = "decimal(10,2)")]
    public decimal IdleFeePerMinute { get; set; } = 2.00m; // Penalty if car stays plugged in after full charge

    [Column("status")]
    public string Status { get; set; } = "AVAILABLE"; // "AVAILABLE", "CHARGING", "RESERVED", "MAINTENANCE"

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
