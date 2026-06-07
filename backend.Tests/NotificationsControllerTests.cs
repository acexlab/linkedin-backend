using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ProLink.API.Controllers;
using ProLink.Application.DTOs.Notification;
using ProLink.Application.DTOs.Common;
using ProLink.Application.Services.Interfaces;
using Xunit;
using FluentAssertions;

namespace ProLink.Tests;

public class NotificationsControllerTests
{
    private readonly Mock<INotificationService> _mockNotificationService;
    private readonly NotificationsController _controller;

    public NotificationsControllerTests()
    {
        _mockNotificationService = new Mock<INotificationService>();
        _controller = new NotificationsController(_mockNotificationService.Object);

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
    public async Task GetNotifications_ReturnsOk_WithNotifications()
    {
        // Arrange
        var notificationsList = new List<NotificationDto>
        {
            new NotificationDto { Id = Guid.NewGuid(), Title = "New Connection", Body = "Someone wants to connect with you." }
        };
        var expectedResponse = new PaginatedResponse<NotificationDto>
        {
            Items = notificationsList,
            Page = 1,
            PageSize = 10,
            TotalCount = 1
        };

        _mockNotificationService.Setup(s => s.GetNotificationsAsync("user-123", 1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.GetNotifications(1, 10, CancellationToken.None);

        // Assert
        var actionResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var apiResponse = actionResult.Value.Should().BeOfType<ApiResponse<PaginatedResponse<NotificationDto>>>().Subject;
        apiResponse.Success.Should().BeTrue();
        apiResponse.Data.Should().BeEquivalentTo(expectedResponse);
    }

    [Fact]
    public async Task MarkAsRead_ReturnsOk_WhenSuccessful()
    {
        // Arrange
        var notificationId = Guid.NewGuid();
        _mockNotificationService.Setup(s => s.MarkAsReadAsync("user-123", notificationId, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.MarkAsRead(notificationId, CancellationToken.None);

        // Assert
        var actionResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var apiResponse = actionResult.Value.Should().BeOfType<ApiResponse<object>>().Subject;
        apiResponse.Success.Should().BeTrue();
    }

    [Fact]
    public async Task MarkAllAsRead_ReturnsOk_WhenSuccessful()
    {
        // Arrange
        _mockNotificationService.Setup(s => s.MarkAllAsReadAsync("user-123", It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.MarkAllAsRead(CancellationToken.None);

        // Assert
        var actionResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var apiResponse = actionResult.Value.Should().BeOfType<ApiResponse<object>>().Subject;
        apiResponse.Success.Should().BeTrue();
    }

    [Fact]
    public async Task GetUnreadCount_ReturnsOk_WithCount()
    {
        // Arrange
        _mockNotificationService.Setup(s => s.GetUnreadCountAsync("user-123", It.IsAny<CancellationToken>()))
            .ReturnsAsync(5);

        // Act
        var result = await _controller.GetUnreadCount(CancellationToken.None);

        // Assert
        var actionResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var apiResponse = actionResult.Value.Should().BeOfType<ApiResponse<int>>().Subject;
        apiResponse.Success.Should().BeTrue();
        apiResponse.Data.Should().Be(5);
    }
}
