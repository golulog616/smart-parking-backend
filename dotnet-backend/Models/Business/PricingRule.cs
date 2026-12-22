using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dotnet_business_api.Models.Business;

[Table("pricing_rules")]
public class PricingRule
{
    [Key]
    [Column("pricing_rule_id")]
    public long PricingRuleId { get; set; }

    [Column("code")]
    public string Code { get; set; } = string.Empty; // e.g. "PR-1"

    [Column("location_id")]
    public long? LocationId { get; set; } // Null = applies to all locations

    [Column("rule_type")]
    public string RuleType { get; set; } = "PEAK"; // "PEAK", "WEEKEND", "OVERSTAY"

    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("multiplier", TypeName = "decimal(4,2)")]
    public decimal Multiplier { get; set; } = 1.00m;

    [Column("start_time")]
    public TimeOnly? StartTime { get; set; } // Maps to PostgreSQL TIME column

    [Column("end_time")]
    public TimeOnly? EndTime { get; set; }

    [Column("days_of_week")]
    public string? DaysOfWeek { get; set; } // e.g. "MON,TUE,WED,THU,FRI"

    [Column("grace_minutes")]
    public int GraceMinutes { get; set; } = 0;

    [Column("overstay_penalty_per_hour", TypeName = "decimal(10,2)")]
    public decimal OverstayPenaltyPerHour { get; set; } = 0m;

    [Column("is_active")]
    public bool IsActive { get; set; } = true;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

