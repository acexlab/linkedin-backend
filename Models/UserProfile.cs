using ProLink.Domain.Common;

namespace ProLink.Domain.Entities;

public class UserProfile : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Headline { get; set; }
    public string? Bio { get; set; }
    public string? Location { get; set; }
    public string? ProfilePhotoUrl { get; set; }
    public string? CoverPhotoUrl { get; set; }
    public string? ProfileUrl { get; set; }
    public bool OpenToWork { get; set; }
    public bool IsHiring { get; set; }
    public bool AutoApplyEnabled { get; set; }
    public string? AutoApplyKeyword { get; set; }
    public string? AutoApplyLocation { get; set; }
    public string? AutoApplyJobType { get; set; }

    public User User { get; set; } = null!;
}
