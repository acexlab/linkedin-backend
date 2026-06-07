using System.Collections.Concurrent;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ProLink.API.Hubs;

[Authorize]
public class PresenceHub : Hub
{
    private static readonly ConcurrentDictionary<string, List<string>> UserConnections = new();

    public static bool IsUserOnline(string userId)
    {
        return UserConnections.TryGetValue(userId, out var connections) && connections.Count > 0;
    }

    public static IReadOnlyList<string> GetOnlineUsers()
    {
        return UserConnections.Keys.ToList();
    }

    public override async Task OnConnectedAsync()
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!string.IsNullOrEmpty(userId))
        {
            var isFirstConnection = false;
            UserConnections.AddOrUpdate(userId,
                [Context.ConnectionId],
                (_, list) =>
                {
                    lock (list)
                    {
                        list.Add(Context.ConnectionId);
                    }
                    return list;
                });

            var list = UserConnections[userId];
            lock (list)
            {
                if (list.Count == 1)
                {
                    isFirstConnection = true;
                }
            }

            if (isFirstConnection)
            {
                await Clients.Others.SendAsync("UserWentOnline", userId);
            }
        }

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!string.IsNullOrEmpty(userId))
        {
            var isLastConnection = false;
            if (UserConnections.TryGetValue(userId, out var list))
            {
                lock (list)
                {
                    list.Remove(Context.ConnectionId);
                    if (list.Count == 0)
                    {
                        isLastConnection = true;
                    }
                }

                if (isLastConnection)
                {
                    UserConnections.TryRemove(userId, out _);
                    await Clients.Others.SendAsync("UserWentOffline", userId);
                }
            }
        }

        await base.OnDisconnectedAsync(exception);
    }
}
