namespace ProLink.Application.Services.Interfaces;

public interface IRazorpayService
{
    Task<RazorpayOrderResult> CreateOrderAsync(decimal amount, string currency, string receiptId, CancellationToken cancellationToken = default);
    bool VerifySignature(string orderId, string paymentId, string signature);
}

public class RazorpayOrderResult
{
    public string Id { get; set; } = string.Empty;
    public string Entity { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string Receipt { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public long CreatedAt { get; set; }
}
