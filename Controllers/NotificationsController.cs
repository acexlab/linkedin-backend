using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.Notification;
using ProLink.Application.Services.Interfaces;

namespace ProLink.API.Controllers;

[Authorize]
public class NotificationsController : ApiControllerBase
{
    private readonly INotificationService _notificationService;

    public NotificationsController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PaginatedResponse<NotificationDto>>>> GetNotifications([FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var result = await _notificationService.GetNotificationsAsync(UserId, page, pageSize, cancellationToken);
        return OkResponse(result, "Notifications retrieved successfully.");
    }

    [HttpPut("{notificationId}/read")]
    public async Task<ActionResult<ApiResponse<object>>> MarkAsRead(Guid notificationId, CancellationToken cancellationToken)
    {
        await _notificationService.MarkAsReadAsync(UserId, notificationId, cancellationToken);
        return OkResponse<object>(null, "Notification marked as read.");
    }

    [HttpPut("read-all")]
    public async Task<ActionResult<ApiResponse<object>>> MarkAllAsRead(CancellationToken cancellationToken)
    {
        await _notificationService.MarkAllAsReadAsync(UserId, cancellationToken);
        return OkResponse<object>(null, "All notifications marked as read.");
    }

    [HttpGet("unread-count")]
    public async Task<ActionResult<ApiResponse<int>>> GetUnreadCount(CancellationToken cancellationToken)
    {
        var result = await _notificationService.GetUnreadCountAsync(UserId, cancellationToken);
        return OkResponse(result, "Unread count retrieved successfully.");
    }
}
