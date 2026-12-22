using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dotnet_business_api.Models.Core;

[Table("bookings")]
public class Booking
{
    [Key]
    [Column("booking_id")]
    public long BookingId { get; set; }

    [Column("code")]
    public string Code { get; set; } = string.Empty; // e.g. "BK-1001"

    [Column("user_id")]
    public long UserId { get; set; }

    [Column("location_id")]
    public long LocationId { get; set; }

    [Column("slot_id")]
    public long SlotId { get; set; }

    [Column("vehicle_no")]
    public string VehicleNumber { get; set; } = string.Empty;

    [Column("vehicle_type")]
    public string VehicleType { get; set; } = "4W"; // "2W" or "4W"

    [Column("start_time")]
    public DateTime StartTime { get; set; }

    [Column("end_time")]
    public DateTime EndTime { get; set; }

    [Column("actual_start_time")]
    public DateTime? ActualStartTime { get; set; }

    [Column("actual_end_time")]
    public DateTime? ActualEndTime { get; set; }

    [Column("overstay_minutes")]
    public int OverstayMinutes { get; set; } = 0;

    [Column("overstay_charge", TypeName = "decimal(10,2)")]
    public decimal OverstayCharge { get; set; } = 0m;

    [Column("amount", TypeName = "decimal(10,2)")]
    public decimal Amount { get; set; }

    [Column("status")]
    public string Status { get; set; } = "PENDING"; // "PENDING", "CONFIRMED", "ACTIVE", "COMPLETED", "CANCELLED", "EXPIRED"

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
