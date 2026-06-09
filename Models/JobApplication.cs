using ProLink.Domain.Common;
using ProLink.Domain.Enums;

namespace ProLink.Domain.Entities;

public class JobApplication : BaseEntity
{
    public Guid JobId { get; set; }
    public string ApplicantId { get; set; } = string.Empty;
    public string? ResumeUrl { get; set; }
    public string? CoverLetter { get; set; }
    public ApplicationStatus Status { get; set; }
    public DateTime AppliedAt { get; set; }

    public JobListing Job { get; set; } = null!;
    public User Applicant { get; set; } = null!;
}
