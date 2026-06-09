using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ProLink.Application.Common.Exceptions;
using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.Network;
using ProLink.Application.Interfaces.Persistence;
using ProLink.Application.Services.Interfaces;
using ProLink.Domain.Entities;
using ProLink.Domain.Enums;

namespace ProLink.Application.Services;

public class NetworkService : INetworkService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly INotificationService _notificationService;
    private readonly IEmailService _emailService;

    public NetworkService(IUnitOfWork unitOfWork, IMapper mapper, INotificationService notificationService, IEmailService emailService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _notificationService = notificationService;
        _emailService = emailService;
    }

    public async Task<PaginatedResponse<ConnectionDto>> GetConnectionsAsync(string userId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _unitOfWork.Connections.Query()
            .Where(c => c.UserId == userId || c.ConnectedUserId == userId)
            .OrderByDescending(c => c.ConnectedAt);

        var total = await query.CountAsync(cancellationToken);
        var connections = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        var items = new List<ConnectionDto>();
        foreach (var c in connections)
            items.Add(await MapConnectionAsync(c, userId, cancellationToken));

        return new PaginatedResponse<ConnectionDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task<ConnectionRequestDto> SendConnectionRequestAsync(string senderId, SendConnectionRequestDto request, CancellationToken cancellationToken = default)
    {
        if (senderId == request.ReceiverId)
            throw new ConflictException("Cannot connect to yourself.");

        var pending = await _unitOfWork.ConnectionRequests.ListAsync(
            r => r.SenderId == senderId && r.ReceiverId == request.ReceiverId && r.Status == ConnectionStatus.Pending,
            cancellationToken);
        if (pending.Count > 0)
            throw new ConflictException("Connection request already sent.");

        var entity = new ConnectionRequest
        {
            Id = Guid.NewGuid(),
            SenderId = senderId,
            ReceiverId = request.ReceiverId,
            Status = ConnectionStatus.Pending,
            SentAt = DateTime.UtcNow,
            Message = request.Message,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.ConnectionRequests.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _notificationService.CreateNotificationAsync(
            request.ReceiverId,
            NotificationType.ConnectionRequestReceived,
            "New connection request",
            "You have a new connection request.",
            senderId,
            entity.Id,
            nameof(ConnectionRequest),
            cancellationToken);

        try
        {
            var receiverUser = await _unitOfWork.Users.GetByIdAsync(request.ReceiverId, cancellationToken);
            if (receiverUser != null && !string.IsNullOrEmpty(receiverUser.Email))
            {
                var senderProfiles = await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == senderId, cancellationToken);
                var sender = senderProfiles.FirstOrDefault();
                var senderName = sender != null ? $"{sender.FirstName} {sender.LastName}".Trim() : "Someone";

                var emailBody = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e0e0e0; border-radius: 8px;'>
                    <h2 style='color: #0A66C2;'>LinkedIn Connection Request</h2>
                    <p>Hello,</p>
                    <p><strong>{senderName}</strong> wants to connect with you on LinkedIn.</p>
                    {(string.IsNullOrEmpty(request.Message) ? "" : $"<p style='background-color: #f4f6f9; padding: 15px; border-left: 4px solid #0A66C2; font-style: italic;'>\"{request.Message}\"</p>")}
                    <div style='margin-top: 25px;'>
                        <a href='http://localhost:4200/network' style='background-color: #0A66C2; color: white; padding: 10px 20px; text-decoration: none; border-radius: 20px; font-weight: bold; display: inline-block;'>View Invitation</a>
                    </div>
                    <hr style='border: 0; border-top: 1px solid #e0e0e0; margin: 25px 0;' />
                    <p style='font-size: 12px; color: #777;'>You are receiving this email because someone invited you to connect on LinkedIn.</p>
                </div>";

                await _emailService.SendEmailAsync(receiverUser.Email, $"{senderName} wants to connect on LinkedIn", emailBody, cancellationToken);
            }
        }
        catch
        {
            // Do not break the connection request creation if email sending fails.
        }

        return await MapConnectionRequestAsync(entity, cancellationToken);
    }

    public async Task<ConnectionDto> AcceptConnectionRequestAsync(string userId, Guid requestId, CancellationToken cancellationToken = default)
    {
        var request = await _unitOfWork.ConnectionRequests.GetByIdAsync(requestId, cancellationToken)
            ?? throw new NotFoundException("Connection request not found.");

        if (request.ReceiverId != userId)
            throw new UnauthorizedException("You cannot accept this request.");
        if (request.Status != ConnectionStatus.Pending)
            throw new ConflictException("Request is no longer pending.");

        request.Status = ConnectionStatus.Accepted;
        request.RespondedAt = DateTime.UtcNow;
        request.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.ConnectionRequests.Update(request);

        var now = DateTime.UtcNow;
        await _unitOfWork.Connections.AddAsync(new Connection
        {
            Id = Guid.NewGuid(),
            UserId = request.SenderId,
            ConnectedUserId = request.ReceiverId,
            ConnectedAt = now,
            CreatedAt = now
        }, cancellationToken);
        await _unitOfWork.Connections.AddAsync(new Connection
        {
            Id = Guid.NewGuid(),
            UserId = request.ReceiverId,
            ConnectedUserId = request.SenderId,
            ConnectedAt = now,
            CreatedAt = now
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var connection = await _unitOfWork.Connections.ListAsync(
            c => c.UserId == userId && c.ConnectedUserId == request.SenderId, cancellationToken);
        return await MapConnectionAsync(connection.First(), userId, cancellationToken);
    }

    public async Task DeclineConnectionRequestAsync(string userId, Guid requestId, CancellationToken cancellationToken = default)
    {
        var request = await _unitOfWork.ConnectionRequests.GetByIdAsync(requestId, cancellationToken)
            ?? throw new NotFoundException("Connection request not found.");

        if (request.ReceiverId != userId)
            throw new UnauthorizedException("You cannot decline this request.");

        request.Status = ConnectionStatus.Declined;
        request.RespondedAt = DateTime.UtcNow;
        request.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.ConnectionRequests.Update(request);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<FollowDto> FollowUserAsync(string followerId, string followingId, CancellationToken cancellationToken = default)
    {
        if (followerId == followingId)
            throw new ConflictException("Cannot follow yourself.");

        var existing = await _unitOfWork.Follows.ListAsync(
            f => f.FollowerId == followerId && f.FollowingId == followingId, cancellationToken);
        if (existing.Count > 0)
            return _mapper.Map<FollowDto>(existing[0]);

        var follow = new Follow
        {
            Id = Guid.NewGuid(),
            FollowerId = followerId,
            FollowingId = followingId,
            FollowedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };
        await _unitOfWork.Follows.AddAsync(follow, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return await MapFollowAsync(follow, cancellationToken);
    }

    public async Task UnfollowUserAsync(string followerId, string followingId, CancellationToken cancellationToken = default)
    {
        var follows = await _unitOfWork.Follows.ListAsync(
            f => f.FollowerId == followerId && f.FollowingId == followingId, cancellationToken);
        foreach (var follow in follows)
            _unitOfWork.Follows.Remove(follow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<SuggestionDto>> GetSuggestionsAsync(string userId, int limit = 10, CancellationToken cancellationToken = default)
    {
        var connectedIds = await _unitOfWork.Connections.Query()
            .Where(c => c.UserId == userId)
            .Select(c => c.ConnectedUserId)
            .ToListAsync(cancellationToken);
        connectedIds.Add(userId);

        var profiles = await _unitOfWork.UserProfiles.Query()
            .Where(p => !connectedIds.Contains(p.UserId))
            .OrderByDescending(p => p.CreatedAt)
            .Take(limit)
            .ToListAsync(cancellationToken);

        return profiles.Select(p => new SuggestionDto
        {
            UserId = p.UserId,
            FullName = $"{p.FirstName} {p.LastName}".Trim(),
            Headline = p.Headline,
            ProfilePhotoUrl = p.ProfilePhotoUrl,
            MutualConnections = 0
        }).ToList();
    }

    private async Task<ConnectionDto> MapConnectionAsync(Connection connection, string currentUserId, CancellationToken cancellationToken)
    {
        var dto = _mapper.Map<ConnectionDto>(connection);
        var otherId = connection.UserId == currentUserId ? connection.ConnectedUserId : connection.UserId;
        var profiles = await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == otherId, cancellationToken);
        var profile = profiles.FirstOrDefault();
        if (profile is not null)
        {
            dto.ConnectedUserName = $"{profile.FirstName} {profile.LastName}".Trim();
            dto.ConnectedUserPhotoUrl = profile.ProfilePhotoUrl;
        }
        return dto;
    }

    private async Task<ConnectionRequestDto> MapConnectionRequestAsync(ConnectionRequest request, CancellationToken cancellationToken)
    {
        var dto = _mapper.Map<ConnectionRequestDto>(request);
        var senderProfiles = await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == request.SenderId, cancellationToken);
        var receiverProfiles = await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == request.ReceiverId, cancellationToken);
        var sender = senderProfiles.FirstOrDefault();
        var receiver = receiverProfiles.FirstOrDefault();
        if (sender is not null) dto.SenderName = $"{sender.FirstName} {sender.LastName}".Trim();
        if (receiver is not null) dto.ReceiverName = $"{receiver.FirstName} {receiver.LastName}".Trim();
        return dto;
    }

    private async Task<FollowDto> MapFollowAsync(Follow follow, CancellationToken cancellationToken)
    {
        var dto = _mapper.Map<FollowDto>(follow);
        var profiles = await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == follow.FollowingId, cancellationToken);
        var profile = profiles.FirstOrDefault();
        if (profile is not null)
            dto.FollowingName = $"{profile.FirstName} {profile.LastName}".Trim();
        return dto;
    }
}
