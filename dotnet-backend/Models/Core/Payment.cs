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

    [Column("payment_method")]
    public string PaymentMethod { get; set; } = "SANDBOX_CARD";

    [Column("transaction_id")]
    public string? TransactionId { get; set; }

    [Column("status")]
    public string Status { get; set; } = "PENDING";

    [Column("paid_at")]
    public DateTime? PaidAt { get; set; }
}

