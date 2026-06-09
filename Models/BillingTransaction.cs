using ProLink.Domain.Common;

namespace ProLink.Domain.Entities;

public class BillingTransaction : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public string RazorpayOrderId { get; set; } = string.Empty;
    public string RazorpayPaymentId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public User User { get; set; } = null!;
}
