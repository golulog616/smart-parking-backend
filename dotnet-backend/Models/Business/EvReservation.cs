using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dotnet_business_api.Models.Business;

/// <summary>
/// Tracks user EV charging reservations, energy consumed (kWh), idle overstay minutes, and total bill.
/// </summary>
[Table("ev_reservations")]
public class EvReservation
{
    [Key]
    [Column("ev_reservation_id")]
    public long EvReservationId { get; set; }

    [Column("user_id")]
    public long UserId { get; set; } // Foreign key to users(user_id)

    [Column("station_id")]
    public long StationId { get; set; } // Foreign key to ev_charging_stations(station_id)

    [Column("booking_id")]
    public long? BookingId { get; set; } // Optional link to main parking booking

    [Column("vehicle_no")]
    public string VehicleNo { get; set; } = string.Empty;

    [Column("start_time")]
    public DateTime StartTime { get; set; }

    [Column("end_time")]
    public DateTime EndTime { get; set; }

    [Column("kwh_consumed", TypeName = "decimal(8,2)")]
    public decimal KwhConsumed { get; set; } = 0m;

    [Column("idle_minutes")]
    public int IdleMinutes { get; set; } = 0; // Minutes car stayed plugged in after 100% charge

    [Column("energy_charge", TypeName = "decimal(10,2)")]
    public decimal EnergyCharge { get; set; } = 0m;

    [Column("idle_fee_charge", TypeName = "decimal(10,2)")]
    public decimal IdleFeeCharge { get; set; } = 0m;

    [Column("total_amount", TypeName = "decimal(10,2)")]
    public decimal TotalAmount { get; set; } = 0m;

    [Column("status")]
    public string Status { get; set; } = "RESERVED"; // "RESERVED", "CHARGING", "COMPLETED", "CANCELLED"

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

