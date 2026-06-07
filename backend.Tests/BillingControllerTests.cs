using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using ProLink.API.Controllers;
using ProLink.Application.Services.Interfaces;
using ProLink.Domain.Entities;
using ProLink.Infrastructure.Data;
using Xunit;
using FluentAssertions;
using Microsoft.Extensions.Logging;

namespace ProLink.Tests;

public class BillingControllerTests
{
    private readonly Mock<IRazorpayService> _mockRazorpayService;
    private readonly Mock<ILogger<BillingController>> _mockLogger;
    private readonly ProLinkDbContext _context;
    private readonly BillingController _controller;

    public BillingControllerTests()
    {
        _mockRazorpayService = new Mock<IRazorpayService>();
        _mockLogger = new Mock<ILogger<BillingController>>();

        // Set up in-memory DbContext
        var options = new DbContextOptionsBuilder<ProLinkDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new ProLinkDbContext(options);

        _controller = new BillingController(_mockRazorpayService.Object, _context, _mockLogger.Object);

        // Setup HttpContext with dummy user details
        var user = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "user-123")
        }, "TestAuth"));

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = user
            }
        };
    }

    [Fact]
    public async Task CreateOrder_ReturnsOk_WhenValid()
    {
        // Arrange
        var request = new CreateOrderRequest { Amount = 100, Currency = "INR" };
        var mockResult = new RazorpayOrderResult
        {
            Id = "order_123",
            Amount = 100,
            Currency = "INR",
            Receipt = "receipt_abc",
            Status = "created"
        };

        _mockRazorpayService.Setup(s => s.CreateOrderAsync(100, "INR", It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockResult);

        // Act
        var result = await _controller.CreateOrder(request, CancellationToken.None);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeAssignableTo<object>().Subject;
    }

    [Fact]
    public async Task VerifyPayment_ReturnsOk_WhenSignatureIsValid()
    {
        // Arrange
        var request = new VerifyPaymentRequest
        {
            OrderId = "order_123",
            PaymentId = "pay_123",
            Signature = "sig_123",
            Amount = 100,
            Currency = "INR",
            Description = "Ad campaign promotion"
        };

        _mockRazorpayService.Setup(s => s.VerifySignature("order_123", "pay_123", "sig_123"))
            .Returns(true);

        // Act
        var result = await _controller.VerifyPayment(request, CancellationToken.None);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        
        // Assert stored transaction
        var savedTransaction = await _context.BillingTransactions.FirstOrDefaultAsync(t => t.RazorpayOrderId == "order_123");
        savedTransaction.Should().NotBeNull();
        savedTransaction!.RazorpayPaymentId.Should().Be("pay_123");
        savedTransaction.Amount.Should().Be(100);
        savedTransaction.UserId.Should().Be("user-123");
    }

    [Fact]
    public async Task VerifyPayment_ReturnsFail_WhenSignatureIsInvalid()
    {
        // Arrange
        var request = new VerifyPaymentRequest
        {
            OrderId = "order_123",
            PaymentId = "pay_123",
            Signature = "sig_invalid",
            Amount = 100,
            Currency = "INR"
        };

        _mockRazorpayService.Setup(s => s.VerifySignature("order_123", "pay_123", "sig_invalid"))
            .Returns(false);

        // Act
        var result = await _controller.VerifyPayment(request, CancellationToken.None);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }
}
