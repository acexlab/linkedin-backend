using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ProLink.API.Hubs;

[Authorize]
public class ChatHub : Hub
{
    public async Task JoinConversation(string conversationId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, conversationId);
        await Clients.OthersInGroup(conversationId).SendAsync("UserJoinedConversation", Context.User?.FindFirst(ClaimTypes.Name)?.Value);
    }

    public async Task LeaveConversation(string conversationId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, conversationId);
        await Clients.OthersInGroup(conversationId).SendAsync("UserLeftConversation", Context.User?.FindFirst(ClaimTypes.Name)?.Value);
    }

    public async Task SendTypingStatus(string conversationId, bool isTyping)
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var userName = Context.User?.FindFirst(ClaimTypes.Name)?.Value;
        await Clients.OthersInGroup(conversationId).SendAsync("ReceiveTypingStatus", conversationId, userId, userName, isTyping);
    }
}
