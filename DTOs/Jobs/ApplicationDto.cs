using ProLink.Domain.Enums;

namespace ProLink.Application.DTOs.Jobs;

public class ApplicationDto
{
    public Guid Id { get; set; }
    public Guid JobId { get; set; }
    public string? JobTitle { get; set; }
    public string ApplicantId { get; set; } = string.Empty;
    public string? ApplicantName { get; set; }
    public string? ResumeUrl { get; set; }
    public string? CoverLetter { get; set; }
    public ApplicationStatus Status { get; set; }
    public DateTime AppliedAt { get; set; }
}

public class ApplyJobRequest
{
    public string? ResumeUrl { get; set; }
    public string? CoverLetter { get; set; }
}
