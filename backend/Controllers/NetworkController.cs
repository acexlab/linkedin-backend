using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.Network;
using ProLink.Application.Services.Interfaces;

namespace ProLink.API.Controllers;

[Authorize]
public class NetworkController : ApiControllerBase
{
    private readonly INetworkService _networkService;

    public NetworkController(INetworkService networkService)
    {
        _networkService = networkService;
    }

    [HttpGet("connections")]
    public async Task<ActionResult<ApiResponse<PaginatedResponse<ConnectionDto>>>> GetConnections([FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var result = await _networkService.GetConnectionsAsync(UserId, page, pageSize, cancellationToken);
        return OkResponse(result, "Connections retrieved successfully.");
    }

    [HttpPost("connect")]
    public async Task<ActionResult<ApiResponse<ConnectionRequestDto>>> Connect([FromBody] SendConnectionRequestDto request, CancellationToken cancellationToken)
    {
        var result = await _networkService.SendConnectionRequestAsync(UserId, request, cancellationToken);
        return OkResponse(result, "Connection request sent.");
    }

    [HttpPost("connect/{requestId}/accept")]
    public async Task<ActionResult<ApiResponse<ConnectionDto>>> AcceptConnection(Guid requestId, CancellationToken cancellationToken)
    {
        var result = await _networkService.AcceptConnectionRequestAsync(UserId, requestId, cancellationToken);
        return OkResponse(result, "Connection request accepted.");
    }

    [HttpPost("connect/{requestId}/decline")]
    public async Task<ActionResult<ApiResponse<object>>> DeclineConnection(Guid requestId, CancellationToken cancellationToken)
    {
        await _networkService.DeclineConnectionRequestAsync(UserId, requestId, cancellationToken);
        return OkResponse<object>(null, "Connection request declined.");
    }

    [HttpPost("follow/{followingId}")]
    public async Task<ActionResult<ApiResponse<FollowDto>>> Follow(string followingId, CancellationToken cancellationToken)
    {
        var result = await _networkService.FollowUserAsync(UserId, followingId, cancellationToken);
        return OkResponse(result, "Successfully followed user.");
    }

    [HttpDelete("follow/{followingId}")]
    public async Task<ActionResult<ApiResponse<object>>> Unfollow(string followingId, CancellationToken cancellationToken)
    {
        await _networkService.UnfollowUserAsync(UserId, followingId, cancellationToken);
        return OkResponse<object>(null, "Successfully unfollowed user.");
    }

    [HttpGet("suggestions")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<SuggestionDto>>>> GetSuggestions([FromQuery] int limit = 10, CancellationToken cancellationToken = default)
    {
        var result = await _networkService.GetSuggestionsAsync(UserId, limit, cancellationToken);
        return OkResponse(result, "Connection suggestions retrieved.");
    }
}
