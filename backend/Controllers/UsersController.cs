using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.User;
using ProLink.Application.Interfaces.Persistence;
using ProLink.Domain.Entities;
using ProLink.Application.Common.Exceptions;
using System.Security.Claims;

namespace ProLink.API.Controllers;

[Authorize]
[Route("api/users")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UsersController(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    private string UserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

    [HttpGet("me")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> GetMe(CancellationToken cancellationToken)
    {
        var profiles = await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == UserId, cancellationToken);
        var profile = profiles.FirstOrDefault()
            ?? throw new NotFoundException("Profile not found.");

        var dto = _mapper.Map<UserProfileDto>(profile);
        return Ok(ApiResponse<UserProfileDto>.Ok(dto, "Current user profile retrieved."));
    }

    [HttpPut("me")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> UpdateMe([FromBody] UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        var profiles = await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == UserId, cancellationToken);
        var profile = profiles.FirstOrDefault()
            ?? throw new NotFoundException("Profile not found.");

        if (request.FirstName is not null) profile.FirstName = request.FirstName;
        if (request.LastName is not null) profile.LastName = request.LastName;
        if (request.Headline is not null) profile.Headline = request.Headline;
        if (request.Bio is not null) profile.Bio = request.Bio;
        if (request.Location is not null) profile.Location = request.Location;
        if (request.ProfilePhotoUrl is not null) profile.ProfilePhotoUrl = request.ProfilePhotoUrl;
        if (request.CoverPhotoUrl is not null) profile.CoverPhotoUrl = request.CoverPhotoUrl;
        profile.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.UserProfiles.Update(profile);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = _mapper.Map<UserProfileDto>(profile);
        return Ok(ApiResponse<UserProfileDto>.Ok(dto, "Profile updated successfully."));
    }

    [HttpPost("me/profile-picture")]
    public async Task<ActionResult<ApiResponse<string>>> UploadProfilePicture([FromBody] UploadPhotoRequest request, CancellationToken cancellationToken)
    {
        var profiles = await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == UserId, cancellationToken);
        var profile = profiles.FirstOrDefault()
            ?? throw new NotFoundException("Profile not found.");

        profile.ProfilePhotoUrl = request.Url;
        profile.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.UserProfiles.Update(profile);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<string>.Ok(request.Url, "Profile picture updated successfully."));
    }

    [HttpPost("me/cover-photo")]
    public async Task<ActionResult<ApiResponse<string>>> UploadCoverPhoto([FromBody] UploadPhotoRequest request, CancellationToken cancellationToken)
    {
        var profiles = await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == UserId, cancellationToken);
        var profile = profiles.FirstOrDefault()
            ?? throw new NotFoundException("Profile not found.");

        profile.CoverPhotoUrl = request.Url;
        profile.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.UserProfiles.Update(profile);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<string>.Ok(request.Url, "Cover photo updated successfully."));
    }

    [HttpGet("{userId}")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> GetUser(string userId, CancellationToken cancellationToken)
    {
        var profiles = await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == userId, cancellationToken);
        var profile = profiles.FirstOrDefault()
            ?? throw new NotFoundException("Profile not found.");

        var dto = _mapper.Map<UserProfileDto>(profile);
        return Ok(ApiResponse<UserProfileDto>.Ok(dto, "User profile retrieved successfully."));
    }

    [HttpDelete("me")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteAccount(CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(UserId, cancellationToken)
            ?? throw new NotFoundException("User not found.");

        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(null, "Account deactivated successfully."));
    }
}

public class UploadPhotoRequest
{
    public required string Url { get; set; }
}
