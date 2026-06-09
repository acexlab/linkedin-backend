using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProLink.Application.DTOs.Common;
using ProLink.Application.Services.Interfaces;
using ProLink.Domain.Entities;
using ProLink.Infrastructure.Data;

namespace ProLink.API.Controllers;

[Authorize]
public class BillingController : ApiControllerBase
{
    private readonly IRazorpayService _razorpayService;
    private readonly ProLinkDbContext _context;
    private readonly ILogger<BillingController> _logger;

    public BillingController(IRazorpayService razorpayService, ProLinkDbContext context, ILogger<BillingController> logger)
    {
        _razorpayService = razorpayService;
        _context = context;
        _logger = logger;
    }

    [HttpPost("order")]
    public async Task<ActionResult<ApiResponse<RazorpayOrderResult>>> CreateOrder([FromBody] CreateOrderRequest request, CancellationToken cancellationToken)
    {
        if (request.Amount <= 0)
        {
            return BadRequest(ApiResponse<RazorpayOrderResult>.Fail("Amount must be greater than zero."));
        }

        try
        {
            var receiptId = $"receipt_{Guid.NewGuid().ToString("N").Substring(0, 10)}";
            var orderResult = await _razorpayService.CreateOrderAsync(request.Amount, request.Currency, receiptId, cancellationToken);
            return Ok(ApiResponse<RazorpayOrderResult>.Ok(orderResult, "Razorpay order created successfully."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create Razorpay order.");
            return BadRequest(ApiResponse<RazorpayOrderResult>.Fail($"Order creation failed: {ex.Message}"));
        }
    }

    [HttpPost("verify")]
    public async Task<ActionResult<ApiResponse<BillingTransaction>>> VerifyPayment([FromBody] VerifyPaymentRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(request.OrderId) || string.IsNullOrEmpty(request.PaymentId) || string.IsNullOrEmpty(request.Signature))
        {
            return BadRequest(ApiResponse<BillingTransaction>.Fail("Payment validation details are incomplete."));
        }

        var isValid = _razorpayService.VerifySignature(request.OrderId, request.PaymentId, request.Signature);
        if (!isValid)
        {
            _logger.LogWarning("Razorpay payment signature mismatch. OrderId: {OrderId}, PaymentId: {PaymentId}", request.OrderId, request.PaymentId);
            return BadRequest(ApiResponse<BillingTransaction>.Fail("Payment signature verification failed."));
        }

        try
        {
            var transaction = new BillingTransaction
            {
                Id = Guid.NewGuid(),
                UserId = UserId,
                RazorpayOrderId = request.OrderId,
                RazorpayPaymentId = request.PaymentId,
                Amount = request.Amount,
                Currency = request.Currency,
                Status = "Paid",
                Description = request.Description,
                CreatedAt = DateTime.UtcNow
            };

            await _context.BillingTransactions.AddAsync(transaction, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Saved verified billing transaction. UserId={UserId}, OrderId={OrderId}, PaymentId={PaymentId}", UserId, request.OrderId, request.PaymentId);
            return Ok(ApiResponse<BillingTransaction>.Ok(transaction, "Payment verified and transaction recorded successfully."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error recording billing transaction.");
            return BadRequest(ApiResponse<BillingTransaction>.Fail($"Failed to record transaction: {ex.Message}"));
        }
    }

    [HttpGet("history")]
    public async Task<ActionResult<ApiResponse<IEnumerable<BillingTransaction>>>> GetHistory(CancellationToken cancellationToken)
    {
        try
        {
            var history = await _context.BillingTransactions
                .Where(t => t.UserId == UserId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync(cancellationToken);

            return Ok(ApiResponse<IEnumerable<BillingTransaction>>.Ok(history, "Billing transactions retrieved successfully."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving billing transaction history.");
            return BadRequest(ApiResponse<IEnumerable<BillingTransaction>>.Fail($"Failed to retrieve history: {ex.Message}"));
        }
    }
}

public class CreateOrderRequest
{
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "INR";
}

public class VerifyPaymentRequest
{
    public string OrderId { get; set; } = string.Empty;
    public string PaymentId { get; set; } = string.Empty;
    public string Signature { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "INR";
    public string Description { get; set; } = string.Empty;
}
