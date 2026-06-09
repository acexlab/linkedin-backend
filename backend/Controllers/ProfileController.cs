using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProLink.Application.DTOs.Common;
using ProLink.Application.DTOs.User;
using ProLink.Application.Interfaces.Persistence;
using ProLink.Application.Services.Interfaces;
using ProLink.Domain.Entities;
using ProLink.Application.Common.Exceptions;

namespace ProLink.API.Controllers;

[Authorize]
public class ProfileController : ApiControllerBase
{
    private readonly IProfileService _profileService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ProfileController(IProfileService profileService, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _profileService = profileService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    [HttpGet("{userId}")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> GetProfile(string userId, CancellationToken cancellationToken)
    {
        var result = await _profileService.GetProfileAsync(userId, cancellationToken);
        return OkResponse(result, "Profile retrieved successfully.");
    }

    [HttpGet("me")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> GetMyProfile(CancellationToken cancellationToken)
    {
        var result = await _profileService.GetProfileAsync(UserId, cancellationToken);
        return OkResponse(result, "My profile retrieved successfully.");
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetUser(string userId, CancellationToken cancellationToken)
    {
        var result = await _profileService.GetUserAsync(userId, cancellationToken);
        return OkResponse(result, "User data retrieved successfully.");
    }

    [HttpPut]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> UpdateProfile([FromBody] UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        var result = await _profileService.UpdateProfileAsync(UserId, request, cancellationToken);
        return OkResponse(result, "Profile updated successfully.");
    }

    [HttpPost("experience")]
    public async Task<ActionResult<ApiResponse<ExperienceDto>>> AddExperience([FromBody] AddExperienceRequest request, CancellationToken cancellationToken)
    {
        var result = await _profileService.AddExperienceAsync(UserId, request, cancellationToken);
        return OkResponse(result, "Experience added successfully.");
    }

    [HttpPost("education")]
    public async Task<ActionResult<ApiResponse<EducationDto>>> AddEducation([FromBody] AddEducationRequest request, CancellationToken cancellationToken)
    {
        var result = await _profileService.AddEducationAsync(UserId, request, cancellationToken);
        return OkResponse(result, "Education added successfully.");
    }

    [HttpPost("skill")]
    public async Task<ActionResult<ApiResponse<SkillDto>>> AddSkill([FromBody] AddSkillRequest request, CancellationToken cancellationToken)
    {
        var result = await _profileService.AddSkillAsync(UserId, request, cancellationToken);
        return OkResponse(result, "Skill added successfully.");
    }

    [HttpPost("{profileUserId}/view")]
    public async Task<ActionResult<ApiResponse<object>>> RecordView(string profileUserId, CancellationToken cancellationToken)
    {
        await _profileService.RecordProfileViewAsync(profileUserId, UserId, cancellationToken);
        return OkResponse<object>(null, "Profile view recorded.");
    }

    [HttpGet("search")]
    public async Task<ActionResult<ApiResponse<PaginatedResponse<UserProfileDto>>>> Search([FromQuery] string query, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var result = await _profileService.SearchProfilesAsync(query, page, pageSize, cancellationToken);
        return OkResponse(result, "Profile search completed.");
    }

    [HttpPut("about")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> UpdateAbout([FromBody] UpdateAboutRequest request, CancellationToken cancellationToken)
    {
        var profiles = await _unitOfWork.UserProfiles.ListAsync(p => p.UserId == UserId, cancellationToken);
        var profile = profiles.FirstOrDefault()
            ?? throw new NotFoundException("Profile not found.");

        profile.Bio = request.About;
        profile.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.UserProfiles.Update(profile);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = _mapper.Map<UserProfileDto>(profile);
        return OkResponse(dto, "About section updated.");
    }

    // --- EXPERIENCE ---
    [HttpGet("experience")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ExperienceDto>>>> GetExperience(CancellationToken cancellationToken)
    {
        var items = await _unitOfWork.UserExperiences.ListAsync(e => e.UserId == UserId, cancellationToken);
        var dtos = _mapper.Map<IEnumerable<ExperienceDto>>(items);
        return OkResponse(dtos, "Experiences retrieved.");
    }

    [HttpPut("experience/{id}")]
    public async Task<ActionResult<ApiResponse<ExperienceDto>>> UpdateExperience(Guid id, [FromBody] AddExperienceRequest request, CancellationToken cancellationToken)
    {
        var item = await _unitOfWork.UserExperiences.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Experience not found.");

        if (item.UserId != UserId) throw new UnauthorizedException("Access denied.");

        item.Company = request.Company;
        item.Title = request.Title;
        item.StartDate = request.StartDate;
        item.EndDate = request.EndDate;
        item.IsCurrent = request.IsCurrent;
        item.Description = request.Description;
        item.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.UserExperiences.Update(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = _mapper.Map<ExperienceDto>(item);
        return OkResponse(dto, "Experience updated.");
    }

    [HttpDelete("experience/{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteExperience(Guid id, CancellationToken cancellationToken)
    {
        var item = await _unitOfWork.UserExperiences.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Experience not found.");

        if (item.UserId != UserId) throw new UnauthorizedException("Access denied.");

        _unitOfWork.UserExperiences.Remove(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return OkResponse<object>(null, "Experience deleted.");
    }

    // --- EDUCATION ---
    [HttpGet("education")]
    public async Task<ActionResult<ApiResponse<IEnumerable<EducationDto>>>> GetEducation(CancellationToken cancellationToken)
    {
        var items = await _unitOfWork.UserEducations.ListAsync(e => e.UserId == UserId, cancellationToken);
        var dtos = _mapper.Map<IEnumerable<EducationDto>>(items);
        return OkResponse(dtos, "Educations retrieved.");
    }

    [HttpPut("education/{id}")]
    public async Task<ActionResult<ApiResponse<EducationDto>>> UpdateEducation(Guid id, [FromBody] AddEducationRequest request, CancellationToken cancellationToken)
    {
        var item = await _unitOfWork.UserEducations.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Education not found.");

        if (item.UserId != UserId) throw new UnauthorizedException("Access denied.");

        item.School = request.School;
        item.Degree = request.Degree;
        item.FieldOfStudy = request.FieldOfStudy;
        item.StartYear = request.StartYear;
        item.EndYear = request.EndYear;
        item.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.UserEducations.Update(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = _mapper.Map<EducationDto>(item);
        return OkResponse(dto, "Education updated.");
    }

    [HttpDelete("education/{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteEducation(Guid id, CancellationToken cancellationToken)
    {
        var item = await _unitOfWork.UserEducations.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Education not found.");

        if (item.UserId != UserId) throw new UnauthorizedException("Access denied.");

        _unitOfWork.UserEducations.Remove(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return OkResponse<object>(null, "Education deleted.");
    }

    // --- CERTIFICATIONS ---
    [HttpGet("certifications")]
    public async Task<ActionResult<ApiResponse<IEnumerable<CertificationDto>>>> GetCertifications(CancellationToken cancellationToken)
    {
        var items = await _unitOfWork.UserCertifications.ListAsync(c => c.UserId == UserId, cancellationToken);
        var dtos = _mapper.Map<IEnumerable<CertificationDto>>(items);
        return OkResponse(dtos, "Certifications retrieved.");
    }

    [HttpPost("certifications")]
    public async Task<ActionResult<ApiResponse<CertificationDto>>> AddCertification([FromBody] AddCertificationRequest request, CancellationToken cancellationToken)
    {
        var item = new UserCertification
        {
            Id = Guid.NewGuid(),
            UserId = UserId,
            Name = request.Name,
            Issuer = request.Issuer,
            IssueDate = request.IssueDate,
            ExpiryDate = request.ExpiryDate,
            CredentialUrl = request.CredentialUrl,
            CreatedAt = DateTime.UtcNow
        };
        await _unitOfWork.UserCertifications.AddAsync(item, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = _mapper.Map<CertificationDto>(item);
        return OkResponse(dto, "Certification added.");
    }

    [HttpPut("certifications/{id}")]
    public async Task<ActionResult<ApiResponse<CertificationDto>>> UpdateCertification(Guid id, [FromBody] AddCertificationRequest request, CancellationToken cancellationToken)
    {
        var item = await _unitOfWork.UserCertifications.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Certification not found.");

        if (item.UserId != UserId) throw new UnauthorizedException("Access denied.");

        item.Name = request.Name;
        item.Issuer = request.Issuer;
        item.IssueDate = request.IssueDate;
        item.ExpiryDate = request.ExpiryDate;
        item.CredentialUrl = request.CredentialUrl;
        item.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.UserCertifications.Update(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = _mapper.Map<CertificationDto>(item);
        return OkResponse(dto, "Certification updated.");
    }

    [HttpDelete("certifications/{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteCertification(Guid id, CancellationToken cancellationToken)
    {
        var item = await _unitOfWork.UserCertifications.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Certification not found.");

        if (item.UserId != UserId) throw new UnauthorizedException("Access denied.");

        _unitOfWork.UserCertifications.Remove(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return OkResponse<object>(null, "Certification deleted.");
    }

    // --- SKILLS ---
    [HttpGet("skills")]
    public async Task<ActionResult<ApiResponse<IEnumerable<SkillDto>>>> GetSkills(CancellationToken cancellationToken)
    {
        var items = await _unitOfWork.UserSkills.ListAsync(s => s.UserId == UserId, cancellationToken);
        var dtos = items.Select(s => new SkillDto
        {
            Id = s.Id,
            SkillName = s.SkillName,
            OrderIndex = s.OrderIndex,
            EndorsementCount = 0
        });
        return OkResponse(dtos, "Skills retrieved.");
    }

    [HttpPut("skills")]
    public async Task<ActionResult<ApiResponse<IEnumerable<SkillDto>>>> UpdateSkills([FromBody] IEnumerable<string> skillNames, CancellationToken cancellationToken)
    {
        var existingSkills = await _unitOfWork.UserSkills.ListAsync(s => s.UserId == UserId, cancellationToken);
        foreach (var skill in existingSkills)
        {
            _unitOfWork.UserSkills.Remove(skill);
        }

        int order = 0;
        var newSkills = new List<UserSkill>();
        foreach (var name in skillNames)
        {
            if (string.IsNullOrWhiteSpace(name)) continue;
            var skill = new UserSkill
            {
                Id = Guid.NewGuid(),
                UserId = UserId,
                SkillName = name.Trim(),
                OrderIndex = order++,
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.UserSkills.AddAsync(skill, cancellationToken);
            newSkills.Add(skill);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dtos = newSkills.Select(s => new SkillDto
        {
            Id = s.Id,
            SkillName = s.SkillName,
            OrderIndex = s.OrderIndex,
            EndorsementCount = 0
        });

        return OkResponse(dtos, "Skills updated successfully.");
    }


    [HttpDelete("skills/{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteSkill(Guid id, CancellationToken cancellationToken)
    {
        var item = await _unitOfWork.UserSkills.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Skill not found.");

        if (item.UserId != UserId) throw new UnauthorizedException("Access denied.");

        _unitOfWork.UserSkills.Remove(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return OkResponse<object>(null, "Skill deleted.");
    }

    // --- PROJECTS ---
    [HttpGet("projects")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProjectDto>>>> GetProjects(CancellationToken cancellationToken)
    {
        var items = await _unitOfWork.UserProjects.ListAsync(p => p.UserId == UserId, cancellationToken);
        var dtos = _mapper.Map<IEnumerable<ProjectDto>>(items);
        return OkResponse(dtos, "Projects retrieved.");
    }

    [HttpPost("projects")]
    public async Task<ActionResult<ApiResponse<ProjectDto>>> AddProject([FromBody] AddProjectRequest request, CancellationToken cancellationToken)
    {
        var item = new UserProject
        {
            Id = Guid.NewGuid(),
            UserId = UserId,
            Title = request.Title,
            Description = request.Description,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            ProjectUrl = request.ProjectUrl,
            CreatedAt = DateTime.UtcNow
        };
        await _unitOfWork.UserProjects.AddAsync(item, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = _mapper.Map<ProjectDto>(item);
        return OkResponse(dto, "Project added.");
    }

    [HttpPut("projects/{id}")]
    public async Task<ActionResult<ApiResponse<ProjectDto>>> UpdateProject(Guid id, [FromBody] AddProjectRequest request, CancellationToken cancellationToken)
    {
        var item = await _unitOfWork.UserProjects.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Project not found.");

        if (item.UserId != UserId) throw new UnauthorizedException("Access denied.");

        item.Title = request.Title;
        item.Description = request.Description;
        item.StartDate = request.StartDate;
        item.EndDate = request.EndDate;
        item.ProjectUrl = request.ProjectUrl;
        item.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.UserProjects.Update(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = _mapper.Map<ProjectDto>(item);
        return OkResponse(dto, "Project updated.");
    }

    [HttpDelete("projects/{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteProject(Guid id, CancellationToken cancellationToken)
    {
        var item = await _unitOfWork.UserProjects.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Project not found.");

        if (item.UserId != UserId) throw new UnauthorizedException("Access denied.");

        _unitOfWork.UserProjects.Remove(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return OkResponse<object>(null, "Project deleted.");
    }

    // --- LANGUAGES ---
    [HttpGet("languages")]
    public async Task<ActionResult<ApiResponse<IEnumerable<LanguageDto>>>> GetLanguages(CancellationToken cancellationToken)
    {
        var items = await _unitOfWork.UserLanguages.ListAsync(l => l.UserId == UserId, cancellationToken);
        var dtos = _mapper.Map<IEnumerable<LanguageDto>>(items);
        return OkResponse(dtos, "Languages retrieved.");
    }

    [HttpPost("languages")]
    public async Task<ActionResult<ApiResponse<LanguageDto>>> AddLanguage([FromBody] AddLanguageRequest request, CancellationToken cancellationToken)
    {
        var item = new UserLanguage
        {
            Id = Guid.NewGuid(),
            UserId = UserId,
            Language = request.Language,
            Proficiency = request.Proficiency,
            CreatedAt = DateTime.UtcNow
        };
        await _unitOfWork.UserLanguages.AddAsync(item, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = _mapper.Map<LanguageDto>(item);
        return OkResponse(dto, "Language added.");
    }

    [HttpDelete("languages/{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteLanguage(Guid id, CancellationToken cancellationToken)
    {
        var item = await _unitOfWork.UserLanguages.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Language not found.");

        if (item.UserId != UserId) throw new UnauthorizedException("Access denied.");

        _unitOfWork.UserLanguages.Remove(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return OkResponse<object>(null, "Language deleted.");
    }
}

public class UpdateAboutRequest
{
    public string About { get; set; } = string.Empty;
}
