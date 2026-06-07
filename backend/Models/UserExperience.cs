using ProLink.Domain.Common;

namespace ProLink.Domain.Entities;

public class UserExperience : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsCurrent { get; set; }
    public string? Description { get; set; }

    public User User { get; set; } = null!;
}
