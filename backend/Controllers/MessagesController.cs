using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.Messaging;
using ProLink.Application.Services.Interfaces;
using ProLink.Application.Interfaces.Persistence;
using ProLink.Domain.Entities;
using ProLink.Application.Common.Exceptions;
using System.Security.Claims;

namespace ProLink.API.Controllers;

[Authorize]
[Route("api/messages")]
[ApiController]
public class MessagesController : ControllerBase
{
    private readonly IMessagingService _messagingService;
    private readonly IUnitOfWork _unitOfWork;

    public MessagesController(IMessagingService messagingService, IUnitOfWork unitOfWork)
    {
        _messagingService = messagingService;
        _unitOfWork = unitOfWork;
    }

    private string UserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

    [HttpGet("conversations")]
    public async Task<ActionResult<ApiResponse<PaginatedResponse<ConversationDto>>>> GetConversations([FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var result = await _messagingService.GetConversationsAsync(UserId, page, pageSize, cancellationToken);
        return Ok(ApiResponse<PaginatedResponse<ConversationDto>>.Ok(result, "Conversations retrieved successfully."));
    }

    [HttpPost("conversations")]
    public async Task<ActionResult<ApiResponse<ConversationDto>>> CreateConversation([FromBody] CreateConversationRequest request, CancellationToken cancellationToken)
    {
        var result = await _messagingService.CreateConversationAsync(UserId, request, cancellationToken);
        return Ok(ApiResponse<ConversationDto>.Ok(result, "Conversation created successfully."));
    }

    [HttpGet("{conversationId}")]
    public async Task<ActionResult<ApiResponse<PaginatedResponse<MessageDto>>>> GetMessages(Guid conversationId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var result = await _messagingService.GetMessagesAsync(UserId, conversationId, page, pageSize, cancellationToken);
        return Ok(ApiResponse<PaginatedResponse<MessageDto>>.Ok(result, "Messages retrieved successfully."));
    }

    [HttpPost("{conversationId}")]
    public async Task<ActionResult<ApiResponse<MessageDto>>> SendMessage(Guid conversationId, [FromBody] SendMessageRequest request, CancellationToken cancellationToken)
    {
        var result = await _messagingService.SendMessageAsync(UserId, conversationId, request, cancellationToken);
        return Ok(ApiResponse<MessageDto>.Ok(result, "Message sent successfully."));
    }

    [HttpPut("read/{messageId}")]
    public async Task<ActionResult<ApiResponse<object>>> MarkAsRead(Guid messageId, CancellationToken cancellationToken)
    {
        var message = await _unitOfWork.Messages.GetByIdAsync(messageId, cancellationToken)
            ?? throw new NotFoundException("Message not found.");

        var existingReceipt = await _unitOfWork.MessageReadReceipts.ListAsync(
            r => r.MessageId == messageId && r.UserId == UserId,
            cancellationToken);

        if (!existingReceipt.Any())
        {
            var receipt = new MessageReadReceipt
            {
                Id = Guid.NewGuid(),
                MessageId = messageId,
                UserId = UserId,
                ReadAt = DateTime.UtcNow
            };
            await _unitOfWork.MessageReadReceipts.AddAsync(receipt, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Ok(ApiResponse<object>.Ok(null, "Message marked as read successfully."));
    }
}
