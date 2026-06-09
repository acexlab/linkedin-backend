namespace ProLink.Application.Services.Interfaces;

public interface IRealTimeMessagingService
{
    Task SendMessageAsync(string conversationId, object message);
}
