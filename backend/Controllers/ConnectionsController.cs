using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.Network;
using ProLink.Application.Interfaces.Persistence;
using ProLink.Application.Services.Interfaces;
using ProLink.Domain.Entities;
using ProLink.Domain.Enums;
using ProLink.Application.Common.Exceptions;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace ProLink.API.Controllers;

[Authorize]
[Route("api/connections")]
[ApiController]
public class ConnectionsController : ControllerBase
{
    private readonly INetworkService _networkService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ConnectionsController(INetworkService networkService, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _networkService = networkService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    private string UserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

    [HttpPost("request")]
    public async Task<ActionResult<ApiResponse<ConnectionRequestDto>>> SendRequest([FromBody] SendConnectionRequestDto request, CancellationToken cancellationToken)
    {
        var result = await _networkService.SendConnectionRequestAsync(UserId, request, cancellationToken);
        return Ok(ApiResponse<ConnectionRequestDto>.Ok(result, "Connection request sent."));
    }

    [HttpPut("accept/{requestId}")]
    public async Task<ActionResult<ApiResponse<ConnectionDto>>> AcceptRequest(Guid requestId, CancellationToken cancellationToken)
    {
        var result = await _networkService.AcceptConnectionRequestAsync(UserId, requestId, cancellationToken);
        return Ok(ApiResponse<ConnectionDto>.Ok(result, "Connection request accepted."));
    }

    [HttpPut("reject/{requestId}")]
    public async Task<ActionResult<ApiResponse<object>>> RejectRequest(Guid requestId, CancellationToken cancellationToken)
    {
        await _networkService.DeclineConnectionRequestAsync(UserId, requestId, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null, "Connection request declined."));
    }

    [HttpDelete("withdraw/{requestId}")]
    public async Task<ActionResult<ApiResponse<object>>> WithdrawRequest(Guid requestId, CancellationToken cancellationToken)
    {
        var request = await _unitOfWork.ConnectionRequests.GetByIdAsync(requestId, cancellationToken)
            ?? throw new NotFoundException("Connection request not found.");

        if (request.SenderId != UserId)
            throw new UnauthorizedException("You cannot withdraw this request.");

        if (request.Status != ConnectionStatus.Pending)
            throw new ConflictException("Request is not pending.");

        _unitOfWork.ConnectionRequests.Remove(request);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Ok(ApiResponse<object>.Ok(null, "Connection request withdrawn successfully."));
    }

    [HttpDelete("{connectionId}")]
    public async Task<ActionResult<ApiResponse<object>>> RemoveConnection(Guid connectionId, CancellationToken cancellationToken)
    {
        var connection = await _unitOfWork.Connections.GetByIdAsync(connectionId, cancellationToken)
            ?? throw new NotFoundException("Connection not found.");

        if (connection.UserId != UserId && connection.ConnectedUserId != UserId)
            throw new UnauthorizedException("You cannot remove this connection.");

        // Find symmetric connection
        var symmetric = await _unitOfWork.Connections.ListAsync(
            c => c.UserId == connection.ConnectedUserId && c.ConnectedUserId == connection.UserId,
            cancellationToken);

        _unitOfWork.Connections.Remove(connection);
        foreach (var sym in symmetric)
        {
            _unitOfWork.Connections.Remove(sym);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Ok(ApiResponse<object>.Ok(null, "Connection removed successfully."));
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PaginatedResponse<ConnectionDto>>>> GetConnections([FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var result = await _networkService.GetConnectionsAsync(UserId, page, pageSize, cancellationToken);
        return Ok(ApiResponse<PaginatedResponse<ConnectionDto>>.Ok(result, "Connections retrieved."));
    }

    [HttpGet("pending")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ConnectionRequestDto>>>> GetPendingRequests(CancellationToken cancellationToken)
    {
        var requests = await _unitOfWork.ConnectionRequests.ListAsync(
            r => r.ReceiverId == UserId && r.Status == ConnectionStatus.Pending,
            cancellationToken);

        // Map and populate profiles details
        var dtos = new List<ConnectionRequestDto>();
        foreach (var r in requests)
        {
            var dto = _mapper.Map<ConnectionRequestDto>(r);
            var senderProfiles = await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == r.SenderId, cancellationToken);
            var sender = senderProfiles.FirstOrDefault();
            if (sender is not null) dto.SenderName = $"{sender.FirstName} {sender.LastName}".Trim();
            dtos.Add(dto);
        }

        return Ok(ApiResponse<IEnumerable<ConnectionRequestDto>>.Ok(dtos, "Pending received requests retrieved."));
    }

    [HttpGet("sent")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ConnectionRequestDto>>>> GetSentRequests(CancellationToken cancellationToken)
    {
        var requests = await _unitOfWork.ConnectionRequests.ListAsync(
            r => r.SenderId == UserId && r.Status == ConnectionStatus.Pending,
            cancellationToken);

        var dtos = new List<ConnectionRequestDto>();
        foreach (var r in requests)
        {
            var dto = _mapper.Map<ConnectionRequestDto>(r);
            var receiverProfiles = await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == r.ReceiverId, cancellationToken);
            var receiver = receiverProfiles.FirstOrDefault();
            if (receiver is not null) dto.ReceiverName = $"{receiver.FirstName} {receiver.LastName}".Trim();
            dtos.Add(dto);
        }

        return Ok(ApiResponse<IEnumerable<ConnectionRequestDto>>.Ok(dtos, "Pending sent requests retrieved."));
    }
}
