using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.Network;

namespace ProLink.Application.Services.Interfaces;

public interface INetworkService
{
    Task<PaginatedResponse<ConnectionDto>> GetConnectionsAsync(string userId, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<ConnectionRequestDto> SendConnectionRequestAsync(string senderId, SendConnectionRequestDto request, CancellationToken cancellationToken = default);
    Task<ConnectionDto> AcceptConnectionRequestAsync(string userId, Guid requestId, CancellationToken cancellationToken = default);
    Task DeclineConnectionRequestAsync(string userId, Guid requestId, CancellationToken cancellationToken = default);
    Task<FollowDto> FollowUserAsync(string followerId, string followingId, CancellationToken cancellationToken = default);
    Task UnfollowUserAsync(string followerId, string followingId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SuggestionDto>> GetSuggestionsAsync(string userId, int limit = 10, CancellationToken cancellationToken = default);
}
