namespace ProLink.Application.DTOs.User;

public class UserProfileDto
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}".Trim();
    public string? Headline { get; set; }
    public string? Bio { get; set; }
    public string? Location { get; set; }
    public string? ProfilePhotoUrl { get; set; }
    public string? CoverPhotoUrl { get; set; }
    public string? ProfileUrl { get; set; }
    public bool OpenToWork { get; set; }
    public bool IsHiring { get; set; }
    public int Connections { get; set; }
    public bool AutoApplyEnabled { get; set; }
    public string? AutoApplyKeyword { get; set; }
    public string? AutoApplyLocation { get; set; }
    public string? AutoApplyJobType { get; set; }
    public string Email { get; set; } = string.Empty;
    public IEnumerable<string> Roles { get; set; } = Array.Empty<string>();
    public IEnumerable<ExperienceDto> Experiences { get; set; } = Array.Empty<ExperienceDto>();
    public IEnumerable<EducationDto> Educations { get; set; } = Array.Empty<EducationDto>();
    public IEnumerable<SkillDto> Skills { get; set; } = Array.Empty<SkillDto>();
    public IEnumerable<CertificationDto> Certifications { get; set; } = Array.Empty<CertificationDto>();
    public IEnumerable<ProjectDto> Projects { get; set; } = Array.Empty<ProjectDto>();
    public IEnumerable<LanguageDto> Languages { get; set; } = Array.Empty<LanguageDto>();
}
