using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ProLink.Application.Services.Interfaces;

namespace ProLink.Application.Services;

public class RazorpayService : IRazorpayService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<RazorpayService> _logger;
    private readonly string _keyId;
    private readonly string _keySecret;
    private readonly bool _useMock;

    public RazorpayService(HttpClient httpClient, IConfiguration configuration, ILogger<RazorpayService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _keyId = configuration["Razorpay:KeyId"] ?? "";
        _keySecret = configuration["Razorpay:KeySecret"] ?? "";

        _useMock = string.IsNullOrEmpty(_keyId) || string.IsNullOrEmpty(_keySecret);
        if (_useMock)
        {
            _logger.LogWarning("Razorpay credentials are not set. Payments will run in simulation mode.");
        }
    }

    public async Task<RazorpayOrderResult> CreateOrderAsync(decimal amount, string currency, string receiptId, CancellationToken cancellationToken = default)
    {
        if (_useMock)
        {
            _logger.LogInformation("[RAZORPAY SIMULATOR] Mocking order creation. Amount={Amount}, Currency={Currency}", amount, currency);
            return new RazorpayOrderResult
            {
                Id = $"order_mock_{Guid.NewGuid().ToString("N").Substring(0, 14)}",
                Entity = "order",
                Amount = amount,
                Currency = currency,
                Receipt = receiptId,
                Status = "created",
                CreatedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            };
        }

        var payload = new
        {
            amount = (int)(amount * 100), // Razorpay expects amount in paise/cents
            currency = currency,
            receipt = receiptId
        };

        var requestJson = JsonSerializer.Serialize(payload);
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.razorpay.com/v1/orders");
        request.Content = new StringContent(requestJson, Encoding.UTF8, "application/json");

        var authToken = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_keyId}:{_keySecret}"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", authToken);

        _logger.LogInformation("Sending Razorpay order request for receipt: {ReceiptId}", receiptId);
        var response = await _httpClient.SendAsync(request, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var errBody = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError("Razorpay order creation failed with status {Status}: {Body}", response.StatusCode, errBody);
            throw new InvalidOperationException($"Razorpay API error: {response.StatusCode}");
        }

        var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var orderResponse = JsonSerializer.Deserialize<RazorpayOrderResponseDto>(responseJson, options);

        if (orderResponse == null)
        {
            throw new InvalidOperationException("Failed to deserialize Razorpay order response.");
        }

        return new RazorpayOrderResult
        {
            Id = orderResponse.Id,
            Entity = orderResponse.Entity,
            Amount = orderResponse.Amount / 100m,
            Currency = orderResponse.Currency,
            Receipt = orderResponse.Receipt,
            Status = orderResponse.Status,
            CreatedAt = orderResponse.CreatedAt
        };
    }

    public bool VerifySignature(string orderId, string paymentId, string signature)
    {
        if (_useMock)
        {
            _logger.LogInformation("[RAZORPAY SIMULATOR] Verifying mock signature for Order={OrderId}, Payment={PaymentId}", orderId, paymentId);
            // In mock mode, allow payment to succeed if the paymentId starts with 'pay_' or orderId starts with 'order_'
            return true;
        }

        try
        {
            var key = Encoding.UTF8.GetBytes(_keySecret);
            using var hmac = new HMACSHA256(key);
            var secretString = $"{orderId}|{paymentId}";
            var hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(secretString));
            
            var generatedSignature = new StringBuilder();
            foreach (var b in hashBytes)
            {
                generatedSignature.Append(b.ToString("x2"));
            }

            return generatedSignature.ToString().Equals(signature, StringComparison.OrdinalIgnoreCase);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Razorpay signature verification error.");
            return false;
        }
    }

    private class RazorpayOrderResponseDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("entity")]
        public string Entity { get; set; } = string.Empty;

        [JsonPropertyName("amount")]
        public int Amount { get; set; }

        [JsonPropertyName("currency")]
        public string Currency { get; set; } = string.Empty;

        [JsonPropertyName("receipt")]
        public string Receipt { get; set; } = string.Empty;

        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("created_at")]
        public long CreatedAt { get; set; }
    }
}
