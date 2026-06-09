using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ProLink.API.Hubs;

[Authorize]
public class NotificationHub : Hub
{
    // Real-time notifications are pushed server-to-client using IHubContext<NotificationHub>
    // Clients.User(userId).SendAsync("ReceiveNotification", notificationDto);
}
