using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.User;

namespace ProLink.Application.Services.Interfaces;

public interface IProfileService
{
    Task<UserDto> GetUserAsync(string userId, CancellationToken cancellationToken = default);
    Task<UserProfileDto> GetProfileAsync(string userId, CancellationToken cancellationToken = default);
    Task<UserProfileDto> UpdateProfileAsync(string userId, UpdateProfileRequest request, CancellationToken cancellationToken = default);
    Task<ExperienceDto> AddExperienceAsync(string userId, AddExperienceRequest request, CancellationToken cancellationToken = default);
    Task<EducationDto> AddEducationAsync(string userId, AddEducationRequest request, CancellationToken cancellationToken = default);
    Task<SkillDto> AddSkillAsync(string userId, AddSkillRequest request, CancellationToken cancellationToken = default);
    Task RecordProfileViewAsync(string profileUserId, string viewerUserId, CancellationToken cancellationToken = default);
    Task<PaginatedResponse<UserProfileDto>> SearchProfilesAsync(string query, int page, int pageSize, CancellationToken cancellationToken = default);
}
