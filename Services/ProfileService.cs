using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ProLink.Application.Common.Exceptions;
using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.User;
using ProLink.Application.Interfaces.Persistence;
using ProLink.Application.Services.Interfaces;
using ProLink.Domain.Entities;
using ProLink.Domain.Enums;

namespace ProLink.Application.Services;

public class ProfileService : IProfileService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly INotificationService _notificationService;

    public ProfileService(IUnitOfWork unitOfWork, IMapper mapper, INotificationService notificationService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _notificationService = notificationService;
    }

    public async Task<UserDto> GetUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken)
            ?? throw new NotFoundException("User not found.");
        var dto = _mapper.Map<UserDto>(user);
        dto.Roles = await GetRolesAsync(userId, cancellationToken);
        return dto;
    }

    public async Task<UserProfileDto> GetProfileAsync(string userId, CancellationToken cancellationToken = default)
    {
        var profiles = await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == userId, cancellationToken);
        var profile = profiles.FirstOrDefault()
            ?? throw new NotFoundException("Profile not found.");

        var dto = _mapper.Map<UserProfileDto>(profile);
        
        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        if (user != null)
        {
            dto.Email = user.Email;
            dto.Roles = await GetRolesAsync(userId, cancellationToken);
        }

        dto.Experiences = _mapper.Map<IEnumerable<ExperienceDto>>(
            await _unitOfWork.UserExperiences.ListAsync(e => e.UserId == userId, cancellationToken));
        dto.Educations = _mapper.Map<IEnumerable<EducationDto>>(
            await _unitOfWork.UserEducations.ListAsync(e => e.UserId == userId, cancellationToken));
        var skills = await _unitOfWork.UserSkills.ListAsync(s => s.UserId == userId, cancellationToken);
        dto.Skills = skills.Select(s => new SkillDto
        {
            Id = s.Id,
            SkillName = s.SkillName,
            OrderIndex = s.OrderIndex,
            EndorsementCount = 0
        });
        dto.Certifications = _mapper.Map<IEnumerable<CertificationDto>>(
            await _unitOfWork.UserCertifications.ListAsync(c => c.UserId == userId, cancellationToken));
        dto.Projects = _mapper.Map<IEnumerable<ProjectDto>>(
            await _unitOfWork.UserProjects.ListAsync(p => p.UserId == userId, cancellationToken));
        dto.Languages = _mapper.Map<IEnumerable<LanguageDto>>(
            await _unitOfWork.UserLanguages.ListAsync(l => l.UserId == userId, cancellationToken));
        dto.Connections = await _unitOfWork.Connections.Query()
            .CountAsync(c => c.UserId == userId || c.ConnectedUserId == userId, cancellationToken);
        return dto;
    }

    public async Task<UserProfileDto> UpdateProfileAsync(string userId, UpdateProfileRequest request, CancellationToken cancellationToken = default)
    {
        var profiles = await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == userId, cancellationToken);
        var profile = profiles.FirstOrDefault()
            ?? throw new NotFoundException("Profile not found.");

        if (request.FirstName is not null) profile.FirstName = request.FirstName;
        if (request.LastName is not null) profile.LastName = request.LastName;
        if (request.Headline is not null) profile.Headline = request.Headline;
        if (request.Bio is not null) profile.Bio = request.Bio;
        if (request.Location is not null) profile.Location = request.Location;
        if (request.ProfilePhotoUrl is not null) profile.ProfilePhotoUrl = request.ProfilePhotoUrl;
        if (request.CoverPhotoUrl is not null) profile.CoverPhotoUrl = request.CoverPhotoUrl;
        if (request.OpenToWork.HasValue) profile.OpenToWork = request.OpenToWork.Value;
        if (request.IsHiring.HasValue) profile.IsHiring = request.IsHiring.Value;
        if (request.AutoApplyEnabled.HasValue) profile.AutoApplyEnabled = request.AutoApplyEnabled.Value;
        if (request.AutoApplyKeyword is not null) profile.AutoApplyKeyword = request.AutoApplyKeyword;
        if (request.AutoApplyLocation is not null) profile.AutoApplyLocation = request.AutoApplyLocation;
        if (request.AutoApplyJobType is not null) profile.AutoApplyJobType = request.AutoApplyJobType;
        profile.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.UserProfiles.Update(profile);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return await GetProfileAsync(userId, cancellationToken);
    }

    public async Task<ExperienceDto> AddExperienceAsync(string userId, AddExperienceRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new UserExperience
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Company = request.Company,
            Title = request.Title,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            IsCurrent = request.IsCurrent,
            Description = request.Description,
            CreatedAt = DateTime.UtcNow
        };
        await _unitOfWork.UserExperiences.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Fetch connections
        var connections = await _unitOfWork.Connections.ListAsync(
            c => c.UserId == userId || c.ConnectedUserId == userId,
            cancellationToken);
        var connectionUserIds = connections
            .Select(c => c.UserId == userId ? c.ConnectedUserId : c.UserId)
            .Distinct()
            .Where(id => id != userId)
            .ToList();

        var profileList = await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == userId, cancellationToken);
        var authorName = profileList.FirstOrDefault() is { } prof ? $"{prof.FirstName} {prof.LastName}".Trim() : "A connection";

        foreach (var connUserId in connectionUserIds)
        {
            await _notificationService.CreateNotificationAsync(
                connUserId,
                NotificationType.WorkAnniversary,
                "New position update",
                $"{authorName} started a new position as {entity.Title} at {entity.Company}.",
                userId,
                entity.Id,
                "Experience",
                cancellationToken);
        }

        return _mapper.Map<ExperienceDto>(entity);
    }

    public async Task<EducationDto> AddEducationAsync(string userId, AddEducationRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new UserEducation
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            School = request.School,
            Degree = request.Degree,
            FieldOfStudy = request.FieldOfStudy,
            StartYear = request.StartYear,
            EndYear = request.EndYear,
            CreatedAt = DateTime.UtcNow
        };
        await _unitOfWork.UserEducations.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return _mapper.Map<EducationDto>(entity);
    }

    public async Task<SkillDto> AddSkillAsync(string userId, AddSkillRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new UserSkill
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            SkillName = request.SkillName,
            OrderIndex = request.OrderIndex,
            CreatedAt = DateTime.UtcNow
        };
        await _unitOfWork.UserSkills.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return _mapper.Map<SkillDto>(entity);
    }

    public async Task RecordProfileViewAsync(string profileUserId, string viewerUserId, CancellationToken cancellationToken = default)
    {
        if (profileUserId == viewerUserId)
            return;

        var view = new ProfileView
        {
            Id = Guid.NewGuid(),
            ProfileUserId = profileUserId,
            ViewerUserId = viewerUserId,
            ViewedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };
        await _unitOfWork.ProfileViews.AddAsync(view, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<PaginatedResponse<UserProfileDto>> SearchProfilesAsync(string query, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var q = query.Trim().ToLowerInvariant();
        var profiles = _unitOfWork.UserProfiles.Query()
            .Where(p =>
                p.FirstName.ToLower().Contains(q) ||
                p.LastName.ToLower().Contains(q) ||
                (p.Headline != null && p.Headline.ToLower().Contains(q)));

        var total = await profiles.CountAsync(cancellationToken);
        var items = await profiles
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PaginatedResponse<UserProfileDto>
        {
            Items = _mapper.Map<List<UserProfileDto>>(items),
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    private async Task<IEnumerable<string>> GetRolesAsync(string userId, CancellationToken cancellationToken)
    {
        var userRoles = await _unitOfWork.UserRoles.ListAsync(ur => ur.UserId == userId, cancellationToken);
        if (userRoles.Count == 0) return Array.Empty<string>();
        var roleIds = userRoles.Select(ur => ur.RoleId).ToHashSet();
        var roles = await _unitOfWork.Roles.ListAsync(r => roleIds.Contains(r.Id), cancellationToken);
        return roles.Select(r => r.Name);
    }
}
