using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.Messaging;
using ProLink.Application.Services.Interfaces;

namespace ProLink.API.Controllers;

[Authorize]
public class MessagingController : ApiControllerBase
{
    private readonly IMessagingService _messagingService;

    public MessagingController(IMessagingService messagingService)
    {
        _messagingService = messagingService;
    }

    [HttpGet("conversations")]
    public async Task<ActionResult<ApiResponse<PaginatedResponse<ConversationDto>>>> GetConversations([FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var result = await _messagingService.GetConversationsAsync(UserId, page, pageSize, cancellationToken);
        return OkResponse(result, "Conversations retrieved successfully.");
    }

    [HttpPost("conversations")]
    public async Task<ActionResult<ApiResponse<ConversationDto>>> CreateConversation([FromBody] CreateConversationRequest request, CancellationToken cancellationToken)
    {
        var result = await _messagingService.CreateConversationAsync(UserId, request, cancellationToken);
        return OkResponse(result, "Conversation created successfully.");
    }

    [HttpGet("conversations/{conversationId}/messages")]
    public async Task<ActionResult<ApiResponse<PaginatedResponse<MessageDto>>>> GetMessages(Guid conversationId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var result = await _messagingService.GetMessagesAsync(UserId, conversationId, page, pageSize, cancellationToken);
        return OkResponse(result, "Messages retrieved successfully.");
    }

    [HttpPost("conversations/{conversationId}/messages")]
    public async Task<ActionResult<ApiResponse<MessageDto>>> SendMessage(Guid conversationId, [FromBody] SendMessageRequest request, CancellationToken cancellationToken)
    {
        var result = await _messagingService.SendMessageAsync(UserId, conversationId, request, cancellationToken);
        return OkResponse(result, "Message sent successfully.");
    }
}
