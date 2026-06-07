using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.Messaging;

namespace ProLink.Application.Services.Interfaces;

public interface IMessagingService
{
    Task<PaginatedResponse<ConversationDto>> GetConversationsAsync(string userId, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<ConversationDto> CreateConversationAsync(string userId, CreateConversationRequest request, CancellationToken cancellationToken = default);
    Task<PaginatedResponse<MessageDto>> GetMessagesAsync(string userId, Guid conversationId, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<MessageDto> SendMessageAsync(string userId, Guid conversationId, SendMessageRequest request, CancellationToken cancellationToken = default);
}
