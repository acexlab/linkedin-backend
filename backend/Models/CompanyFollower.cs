using ProLink.Domain.Common;

namespace ProLink.Domain.Entities;

public class CompanyFollower : BaseEntity
{
    public Guid CompanyId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public DateTime FollowedAt { get; set; }

    public Company Company { get; set; } = null!;
    public User User { get; set; } = null!;
}
