using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dotnet_business_api.Models.Core;

[Table("payments")]
public class Payment
{
    [Key]
    [Column("payment_id")]
    public long PaymentId { get; set; }

    [Column("booking_id")]
    public long BookingId { get; set; }

    [Column("amount", TypeName = "decimal(10,2)")]
    public decimal Amount { get; set; }

    [Column("method")]
    public string PaymentMethod { get; set; } = "UPI"; // "UPI", "CARD", "CASH", "NET_BANKING"

    [Column("status")]
    public string Status { get; set; } = "PENDING"; // "PENDING", "PAID", "FAILED", "REFUNDED"

    [Column("txn_ref")]
    public string? TransactionId { get; set; }

    [Column("paid_at")]
    public DateTime? PaidAt { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
