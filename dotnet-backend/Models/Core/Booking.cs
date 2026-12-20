using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dotnet_business_api.Models.Core;

[Table("bookings")]
public class Booking
{
    [Key]
    [Column("booking_id")]
    public long BookingId { get; set; }

    [Column("user_id")]
    public long UserId { get; set; }

    [Column("slot_id")]
    public long SlotId { get; set; }

    [Column("location_id")]
    public long LocationId { get; set; }

    [Column("vehicle_number")]
    public string VehicleNumber { get; set; } = string.Empty;

    [Column("vehicle_type")]
    public string VehicleType { get; set; } = "4W"; // "2W" or "4W"

    [Column("start_time")]
    public DateTime StartTime { get; set; }

    [Column("end_time")]
    public DateTime? EndTime { get; set; }

    [Column("status")]
    public string Status { get; set; } = "PENDING";
}
