using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dotnet_business_api.Models.Core;

[Table("parking_slots")]
public class ParkingSlot
{
    [Key]
    [Column("slot_id")]
    public long SlotId { get; set; }


    [Column("location_id")]
    public long LocationId { get; set; }


    [Column("slot_number")]
    public string SlotNumber { get; set; } = string.Empty;

    
    [Column("vehicle_type")]
    public string VehicleType { get; set; } = "4W"; // "2W" or "4W"

    
    [Column("status")]
    public string Status { get; set; } = "AVAILABLE";
}
