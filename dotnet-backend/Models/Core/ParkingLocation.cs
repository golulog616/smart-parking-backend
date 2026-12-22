using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dotnet_business_api.Models.Core;

[Table("parking_locations")]
public class ParkingLocation
{
    [Key]
    [Column("location_id")]
    public long LocationId { get; set; }

    [Column("code")]
    public string Code { get; set; } = string.Empty; // e.g. "LOC-1"

    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("address")]
    public string Address { get; set; } = string.Empty;

    [Column("price_per_hour", TypeName = "decimal(10,2)")]
    public decimal RatePerHour { get; set; }

    [Column("open_hours")]
    public string? OpenHours { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
