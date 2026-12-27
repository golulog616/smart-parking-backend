using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dotnet_business_api.Models.Business;

/// <summary>
/// Append-Only Signed Ledger Pattern: Stores positive (+points) for EARNED and negative (-points) for REDEEMED
/// so current balance and lifetime loyalty tier can be computed in a single SQL SUM query.
/// </summary>
[Table("rewards")]
public class RewardTransaction
{
    [Key]
    [Column("reward_id")]
    public long RewardId { get; set; }

    [Column("user_id")]
    public long UserId { get; set; } // Foreign key to users(user_id)

    [Column("booking_id")]
    public long? BookingId { get; set; } // Nullable: null when redeeming points without a new booking e.g. Welcome Bonus or Refer Bonus 

    [Column("points")]
    public int Points { get; set; } // Positive (+50) for EARNED, Negative (-100) for REDEEMED

    [Column("transaction_type")]
    public string TransactionType { get; set; } = "EARNED"; // "EARNED" or "REDEEMED"

    [Column("description")]
    public string Description { get; set; } = string.Empty; // e.g. "Earned 50 pts for Booking BK-1003"

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
