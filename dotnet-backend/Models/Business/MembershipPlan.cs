using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dotnet_business_api.Models.Business;

[Table("memberships")]
public class MembershipPlan
{
    [Key]
    [Column("membership_id")]
    public long MembershipId { get; set; }

    [Column("code")]
    public string Code { get; set; } = string.Empty; // e.g. "MEM-MONTHLY", "MEM-YEARLY"

    [Column("name")]
    public string Name { get; set; } = string.Empty; // e.g. "Gold Monthly Pass"

    [Column("billing_cycle")]
    public string BillingCycle { get; set; } = "MONTHLY"; // "MONTHLY" or "YEARLY"

    [Column("price", TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    [Column("discount_percent", TypeName = "decimal(5,2)")]
    public decimal DiscountPercent { get; set; } // e.g. 15.00 = 15% off on parking

    [Column("duration_days")]// Used in MembershipService to calculate EndDate = StartDate.AddDays(DurationDays)
    public int DurationDays { get; set; } = 30; // 30 for Monthly, 365 for Yearly

    [Column("is_active")]
    public bool IsActive { get; set; } = true;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
