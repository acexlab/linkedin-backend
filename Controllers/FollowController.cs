using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.Network;
using ProLink.Application.Interfaces.Persistence;
using ProLink.Domain.Entities;
using ProLink.Application.Common.Exceptions;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace ProLink.API.Controllers;

[Authorize]
[Route("api/follow")]
[ApiController]
public class FollowController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public FollowController(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    private string UserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

    [HttpPost("user/{userId}")]
    public async Task<ActionResult<ApiResponse<FollowDto>>> FollowUser(string userId, CancellationToken cancellationToken)
    {
        if (UserId == userId)
            return BadRequest(ApiResponse<FollowDto>.Fail("You cannot follow yourself."));

        var targetUser = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken)
            ?? throw new NotFoundException("User to follow not found.");

        var existingFollow = await _unitOfWork.Follows.ListAsync(
            f => f.FollowerId == UserId && f.FollowingId == userId,
            cancellationToken);

        if (existingFollow.Any())
            throw new ConflictException("You are already following this user.");

        var follow = new Follow
        {
            FollowerId = UserId,
            FollowingId = userId,
            FollowedAt = DateTime.UtcNow
        };

        await _unitOfWork.Follows.AddAsync(follow, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = _mapper.Map<FollowDto>(follow);
        var profile = (await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == userId, cancellationToken)).FirstOrDefault();
        if (profile != null)
        {
            dto.FollowingName = $"{profile.FirstName} {profile.LastName}".Trim();
        }

        return Ok(ApiResponse<FollowDto>.Ok(dto, "Successfully followed user."));
    }

    [HttpDelete("user/{userId}")]
    public async Task<ActionResult<ApiResponse<object>>> UnfollowUser(string userId, CancellationToken cancellationToken)
    {
        var existingFollow = await _unitOfWork.Follows.ListAsync(
            f => f.FollowerId == UserId && f.FollowingId == userId,
            cancellationToken);

        var follow = existingFollow.FirstOrDefault()
            ?? throw new NotFoundException("You are not following this user.");

        _unitOfWork.Follows.Remove(follow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(null, "Successfully unfollowed user."));
    }

    [HttpPost("company/{companyId}")]
    public async Task<ActionResult<ApiResponse<object>>> FollowCompany(Guid companyId, CancellationToken cancellationToken)
    {
        var company = await _unitOfWork.Companies.GetByIdAsync(companyId, cancellationToken)
            ?? throw new NotFoundException("Company not found.");

        var existingFollow = await _unitOfWork.CompanyFollowers.ListAsync(
            cf => cf.CompanyId == companyId && cf.UserId == UserId,
            cancellationToken);

        if (existingFollow.Any())
            throw new ConflictException("You are already following this company.");

        var companyFollower = new CompanyFollower
        {
            CompanyId = companyId,
            UserId = UserId,
            FollowedAt = DateTime.UtcNow
        };

        await _unitOfWork.CompanyFollowers.AddAsync(companyFollower, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(null, "Successfully followed company."));
    }

    [HttpDelete("company/{companyId}")]
    public async Task<ActionResult<ApiResponse<object>>> UnfollowCompany(Guid companyId, CancellationToken cancellationToken)
    {
        var existingFollow = await _unitOfWork.CompanyFollowers.ListAsync(
            cf => cf.CompanyId == companyId && cf.UserId == UserId,
            cancellationToken);

        var follow = existingFollow.FirstOrDefault()
            ?? throw new NotFoundException("You are not following this company.");

        _unitOfWork.CompanyFollowers.Remove(follow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(null, "Successfully unfollowed company."));
    }
}
