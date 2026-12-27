using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dotnet_business_api.Models.Business;

[Table("user_memberships")]
public class UserMembership
{
    [Key]
    [Column("user_membership_id")]
    public long UserMembershipId { get; set; }

    [Column("user_id")]
    public long UserId { get; set; } // Foreign key to users(user_id)

    [Column("membership_id")]
    public long MembershipId { get; set; } // Foreign key to memberships(membership_id)

    [Column("start_date")]
    public DateTime StartDate { get; set; } = DateTime.UtcNow;//To match with Npgsql TIMESTAMPTZ

    [Column("end_date")]
    public DateTime EndDate { get; set; } // Calculated via StartDate.AddDays(plan.DurationDays)

    [Column("status")]
    public string Status { get; set; } = "ACTIVE"; // "ACTIVE", "EXPIRED", "CANCELLED"

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

