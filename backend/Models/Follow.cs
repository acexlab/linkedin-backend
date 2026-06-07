using ProLink.Domain.Common;

namespace ProLink.Domain.Entities;

public class Follow : BaseEntity
{
    public string FollowerId { get; set; } = string.Empty;
    public string FollowingId { get; set; } = string.Empty;
    public DateTime FollowedAt { get; set; }

    public User Follower { get; set; } = null!;
    public User Following { get; set; } = null!;
}
