using Microsoft.AspNetCore.SignalR;
using ProLink.API.Hubs;
using ProLink.Application.Services.Interfaces;

namespace ProLink.API.Services;

public class RealTimeMessagingService : IRealTimeMessagingService
{
    private readonly IHubContext<ChatHub> _hubContext;

    public RealTimeMessagingService(IHubContext<ChatHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task SendMessageAsync(string conversationId, object message)
    {
        await _hubContext.Clients.Group(conversationId).SendAsync("ReceiveMessage", message);
    }
}
