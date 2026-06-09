using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.Notification;
using ProLink.Domain.Enums;

namespace ProLink.Application.Services.Interfaces;

public interface INotificationService
{
    Task<PaginatedResponse<NotificationDto>> GetNotificationsAsync(string userId, int page, int pageSize, CancellationToken cancellationToken = default);
    Task MarkAsReadAsync(string userId, Guid notificationId, CancellationToken cancellationToken = default);
    Task MarkAllAsReadAsync(string userId, CancellationToken cancellationToken = default);
    Task<int> GetUnreadCountAsync(string userId, CancellationToken cancellationToken = default);
    Task CreateNotificationAsync(string userId, NotificationType type, string title, string body, string? sourceUserId = null, Guid? sourceEntityId = null, string? sourceEntityType = null, CancellationToken cancellationToken = default);
}
