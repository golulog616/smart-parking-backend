using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dotnet_business_api.Models.Core;

[Table("parking_slots")]
public class ParkingSlot
{
    [Key]
    [Column("slot_id")]
    public long SlotId { get; set; }

    [Column("code")]
    public string Code { get; set; } = string.Empty; // e.g. "LOC-1-S1"

    [Column("location_id")]
    public long LocationId { get; set; }

    [Column("label")]
    public string SlotNumber { get; set; } = string.Empty; // e.g. "A1", "A2"

    [Column("slot_type")]
    public string SlotType { get; set; } = "REGULAR"; // "REGULAR" or "EV"

    [Column("vehicle_type")]
    public string VehicleType { get; set; } = "4W"; // "2W" or "4W"

    [Column("status")]
    public string Status { get; set; } = "AVAILABLE"; // "AVAILABLE", "HELD", "OCCUPIED", "OUT_OF_SERVICE"
}
