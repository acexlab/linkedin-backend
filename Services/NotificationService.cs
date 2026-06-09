using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ProLink.Application.Common.Exceptions;
using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.Notification;
using ProLink.Application.Interfaces.Persistence;
using ProLink.Application.Services.Interfaces;
using ProLink.Domain.Entities;
using ProLink.Domain.Enums;

namespace ProLink.Application.Services;

public class NotificationService : INotificationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IRealTimeNotificationService _realTimeNotificationService;

    public NotificationService(
        IUnitOfWork unitOfWork, 
        IMapper mapper,
        IRealTimeNotificationService realTimeNotificationService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _realTimeNotificationService = realTimeNotificationService;
    }

    public async Task<PaginatedResponse<NotificationDto>> GetNotificationsAsync(string userId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _unitOfWork.Notifications.Query()
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt);

        var total = await query.CountAsync(cancellationToken);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);

        return new PaginatedResponse<NotificationDto>
        {
            Items = _mapper.Map<List<NotificationDto>>(items),
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task MarkAsReadAsync(string userId, Guid notificationId, CancellationToken cancellationToken = default)
    {
        var notification = await _unitOfWork.Notifications.GetByIdAsync(notificationId, cancellationToken)
            ?? throw new NotFoundException("Notification not found.");
        if (notification.UserId != userId)
            throw new UnauthorizedException("You cannot modify this notification.");

        notification.IsRead = true;
        notification.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Notifications.Update(notification);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task MarkAllAsReadAsync(string userId, CancellationToken cancellationToken = default)
    {
        var notifications = await _unitOfWork.Notifications.ListAsync(
            n => n.UserId == userId && !n.IsRead, cancellationToken);
        foreach (var notification in notifications)
        {
            notification.IsRead = true;
            notification.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.Notifications.Update(notification);
        }
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> GetUnreadCountAsync(string userId, CancellationToken cancellationToken = default) =>
        await _unitOfWork.Notifications.Query()
            .CountAsync(n => n.UserId == userId && !n.IsRead, cancellationToken);

    public async Task CreateNotificationAsync(
        string userId,
        NotificationType type,
        string title,
        string body,
        string? sourceUserId = null,
        Guid? sourceEntityId = null,
        string? sourceEntityType = null,
        CancellationToken cancellationToken = default)
    {
        var notification = new Notification
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Type = type,
            Title = title,
            Body = body,
            SourceUserId = sourceUserId,
            SourceEntityId = sourceEntityId,
            SourceEntityType = sourceEntityType,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Notifications.AddAsync(notification, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        try
        {
            var dto = _mapper.Map<NotificationDto>(notification);
            await _realTimeNotificationService.SendNotificationAsync(userId, dto);
        }
        catch
        {
            // Fail silently if real-time push fails (do not fail DB transaction)
        }
    }
}
