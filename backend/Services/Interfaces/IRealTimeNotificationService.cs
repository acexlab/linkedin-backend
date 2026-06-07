namespace ProLink.Application.Services.Interfaces;

public interface IRealTimeNotificationService
{
    Task SendNotificationAsync(string userId, object notification);
}
