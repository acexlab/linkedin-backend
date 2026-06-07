using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ProLink.Application.Common.Exceptions;
using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.Messaging;
using ProLink.Application.Interfaces.Persistence;
using ProLink.Application.Services.Interfaces;
using ProLink.Domain.Entities;
using ProLink.Domain.Enums;

namespace ProLink.Application.Services;

public class MessagingService : IMessagingService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IRealTimeMessagingService _realTimeMessagingService;

    public MessagingService(
        IUnitOfWork unitOfWork, 
        IMapper mapper,
        IRealTimeMessagingService realTimeMessagingService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _realTimeMessagingService = realTimeMessagingService;
    }

    public async Task<PaginatedResponse<ConversationDto>> GetConversationsAsync(string userId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var conversationIds = await _unitOfWork.ConversationParticipants.Query()
            .Where(p => p.UserId == userId && p.LeftAt == null)
            .Select(p => p.ConversationId)
            .ToListAsync(cancellationToken);

        var query = _unitOfWork.Conversations.Query()
            .Where(c => conversationIds.Contains(c.Id))
            .OrderByDescending(c => c.CreatedAt);

        var total = await query.CountAsync(cancellationToken);
        var conversations = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        var items = new List<ConversationDto>();
        foreach (var c in conversations)
            items.Add(await MapConversationAsync(c, userId, cancellationToken));

        return new PaginatedResponse<ConversationDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task<ConversationDto> CreateConversationAsync(string userId, CreateConversationRequest request, CancellationToken cancellationToken = default)
    {
        var participantIds = request.ParticipantIds.Append(userId).Distinct().ToList();
        if (request.Type == ConversationType.Direct && participantIds.Count != 2)
            throw new ConflictException("Direct conversations require exactly two participants.");

        var conversation = new Conversation
        {
            Id = Guid.NewGuid(),
            Type = request.Type,
            Name = request.Name,
            CreatedById = userId,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Conversations.AddAsync(conversation, cancellationToken);

        foreach (var participantId in participantIds)
        {
            await _unitOfWork.ConversationParticipants.AddAsync(new ConversationParticipant
            {
                Id = Guid.NewGuid(),
                ConversationId = conversation.Id,
                UserId = participantId,
                JoinedAt = DateTime.UtcNow,
                IsAdmin = participantId == userId,
                CreatedAt = DateTime.UtcNow
            }, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return await MapConversationAsync(conversation, userId, cancellationToken);
    }

    public async Task<PaginatedResponse<MessageDto>> GetMessagesAsync(string userId, Guid conversationId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        await EnsureParticipantAsync(userId, conversationId, cancellationToken);

        var query = _unitOfWork.Messages.Query()
            .Where(m => m.ConversationId == conversationId && !m.DeletedForAll)
            .OrderByDescending(m => m.SentAt);

        var total = await query.CountAsync(cancellationToken);
        var messages = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        var items = new List<MessageDto>();
        foreach (var m in messages)
            items.Add(await MapMessageAsync(m, userId, cancellationToken));

        return new PaginatedResponse<MessageDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task<MessageDto> SendMessageAsync(string userId, Guid conversationId, SendMessageRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureParticipantAsync(userId, conversationId, cancellationToken);

        var message = new Message
        {
            Id = Guid.NewGuid(),
            ConversationId = conversationId,
            SenderId = userId,
            Content = request.Content,
            SentAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Messages.AddAsync(message, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = await MapMessageAsync(message, userId, cancellationToken);

        try
        {
            await _realTimeMessagingService.SendMessageAsync(conversationId.ToString(), dto);
        }
        catch
        {
            // Fail silently if real-time push fails
        }

        return dto;
    }

    private async Task EnsureParticipantAsync(string userId, Guid conversationId, CancellationToken cancellationToken)
    {
        var participants = await _unitOfWork.ConversationParticipants.ListAsync(
            p => p.ConversationId == conversationId && p.UserId == userId && p.LeftAt == null,
            cancellationToken);
        if (participants.Count == 0)
            throw new UnauthorizedException("You are not a participant in this conversation.");
    }

    private async Task<ConversationDto> MapConversationAsync(Conversation conversation, string userId, CancellationToken cancellationToken)
    {
        var dto = _mapper.Map<ConversationDto>(conversation);
        var participants = await _unitOfWork.ConversationParticipants.ListAsync(
            p => p.ConversationId == conversation.Id && p.LeftAt == null, cancellationToken);
        var participantDtos = new List<ConversationParticipantDto>();
        foreach (var p in participants)
        {
            var profiles = await _unitOfWork.UserProfiles.ListAsync(up => up.UserId == p.UserId, cancellationToken);
            var profile = profiles.FirstOrDefault();
            participantDtos.Add(new ConversationParticipantDto
            {
                UserId = p.UserId,
                DisplayName = profile is null ? null : $"{profile.FirstName} {profile.LastName}".Trim(),
                ProfilePhotoUrl = profile?.ProfilePhotoUrl
            });
        }
        dto.Participants = participantDtos;

        var lastMessage = await _unitOfWork.Messages.Query()
            .Where(m => m.ConversationId == conversation.Id && !m.DeletedForAll)
            .OrderByDescending(m => m.SentAt)
            .FirstOrDefaultAsync(cancellationToken);
        if (lastMessage is not null)
            dto.LastMessage = await MapMessageAsync(lastMessage, userId, cancellationToken);

        return dto;
    }

    private async Task<MessageDto> MapMessageAsync(Message message, string userId, CancellationToken cancellationToken)
    {
        var dto = _mapper.Map<MessageDto>(message);
        var profiles = await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == message.SenderId, cancellationToken);
        var profile = profiles.FirstOrDefault();
        if (profile is not null)
            dto.SenderName = $"{profile.FirstName} {profile.LastName}".Trim();

        dto.IsRead = message.SenderId == userId || await _unitOfWork.MessageReadReceipts.Query()
            .AnyAsync(r => r.MessageId == message.Id && r.UserId == userId, cancellationToken);

        return dto;
    }
}
