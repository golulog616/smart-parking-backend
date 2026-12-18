using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dotnet_business_api.Models.Core;

[Table("parking_locations")]
public class ParkingLocation
{
    [Key]
    [Column("location_id")]
    public long LocationId { get; set; }

    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("area")]
    public string Area { get; set; } = string.Empty;

    [Column("address")]
    public string? Address { get; set; }

    [Column("rate_per_hour", TypeName = "decimal(10,2)")]
    public decimal RatePerHour { get; set; }

    [Column("total_slots")]
    public int TotalSlots { get; set; }
}

